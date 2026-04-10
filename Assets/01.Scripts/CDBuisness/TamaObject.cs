using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using Unity.VisualScripting;

public enum TamaState { Wandering, MovingToGate, InDungeon, Waiting }

public class TamaObject : MonoBehaviour
{
    private TamaData m_Data;
    public TamaData Data => m_Data;
    private SPUM_Costume m_Costume;
    private SPUM_Prefabs m_Prefabs;

    private CancellationTokenSource m_LoopCts;   // 메인 루프용
    private CancellationTokenSource m_ActionCts; // 개별 이동/대기 액션용

    private float m_MoveSpeed = 3.0f; 
    private TamaState m_State = TamaState.Wandering;

    public void Init(TamaData _data)
    {
        m_Data = _data;
        m_Costume = GetComponentInChildren<SPUM_Costume>();
        m_Prefabs = GetComponentInChildren<SPUM_Prefabs>();
        
        if (m_Costume == null) Debug.LogError("[TamaObject] 자식에서 SPUM_Costume을 찾을 수 없습니다!");
        
        // SPUM 애니메이션 시스템 초기화
        if (m_Prefabs != null)
        {
            if (!m_Prefabs.allListsHaveItemsExist()) m_Prefabs.PopulateAnimationLists();
            m_Prefabs.OverrideControllerInit();
            PlayAnimation(PlayerState.IDLE);
        }
        else
        {
            Debug.LogError("[TamaObject] 자식에서 SPUM_Prefabs를 찾을 수 없습니다!");
        }

        // 외형 적용 (비동기지만 Forget으로 실행)
        if (m_Costume != null)
        {
            m_Costume.SetVisualDNA(m_Data.VisualDNA).Forget();
        }

        // 초기 루프 시작
        RestartMainLoop();
    }

    private void PlayAnimation(PlayerState _state, int _index = 0)
    {
        if (m_Prefabs == null) return;
        m_Prefabs.PlayAnimation(_state, _index);
    }

    private void UpdateFacing(float _moveX)
    {
        if (m_Prefabs == null || Mathf.Abs(_moveX) < 0.01f) return;
        
        // SPUM 기본: x > 0 이면 왼쪽을 보는 경우가 많아 -1로 반전 (샘플 코드 기준)
        float scaleX = _moveX > 0 ? -1f : 1f;
        m_Prefabs.transform.localScale = new Vector3(scaleX, 1, 1);
    }



    private Color GetColorByRace(RaceType _race) => _race switch {
        RaceType.Human => Color.white, RaceType.Devil => Color.red, RaceType.Golem => Color.gray, _ => Color.green
    };

    public void SetState(TamaState _state)
    {
        if (m_State == _state) return;
        CDLogger.Log($"[TamaState] '{m_Data.Name}' : {m_State} -> {_state}", CDLogType.Gameplay);
        m_State = _state;
    }

    private void RestartMainLoop()
    {
        // 기존 루프 확실히 정리
        m_LoopCts?.Cancel();
        m_LoopCts?.Dispose();
        m_LoopCts = new CancellationTokenSource();

        UpdateLoop(m_LoopCts.Token).Forget();
    }

    private void StopCurrentAction()
    {
        m_ActionCts?.Cancel();
        m_ActionCts?.Dispose();
        m_ActionCts = new CancellationTokenSource();
    }

    public async UniTask MoveToAsync(Vector3 _targetPos, CancellationToken _token)
    {
        // 1. 목적지 유효성 체크
        Vector2Int targetCell = GridManager.Instance.WorldToCell(_targetPos);
        if (!GridManager.Instance.IsWalkable(targetCell))
        {
            CDLogger.LogWarning($"[MoveTo] 목적지({targetCell})가 이동 불가 구역입니다.");
            // 목적지를 갈 수 있는 가장 가까운 곳으로 보정하거나 대기
        }

        // 2. 현재 작업 중단 및 상태 설정
        StopCurrentAction(); 
        SetState(TamaState.MovingToGate);
        
        // 3. 거리 체크: 이미 너무 가깝다면 이동 생략하고 바로 도착 처리 방지 (최소 0.5초 연출)
        if (Vector3.Distance(transform.position, _targetPos) < 0.2f)
        {
            await UniTask.Delay(500, cancellationToken: _token);
            SetState(TamaState.Waiting);
            return;
        }

        CDLogger.Log($"[MoveTo] '{m_Data.Name}' 이동 시작 -> {_targetPos}", CDLogType.Gameplay);

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        List<Vector3> path = Pathfinder.FindPath(transform.position, _targetPos);
        
        if (path != null && path.Count > 0) {
            foreach (var wp in path) {
                if (linkedCts.Token.IsCancellationRequested) break;
                await MoveStep(wp, linkedCts.Token);
            }
        }
        else {
            // [수정] 경로가 없으면 멍하니 뚫고 가는 게 아니라, 주변 빈 공간으로 한 칸 피신하거나 재시도
            CDLogger.LogWarning($"[MoveTo] '{m_Data.Name}' 경로 탐색 실패. 안전 이동을 시도합니다.");
            
            // 목적지 방향으로 갈 수 있는 데까지만 한 걸음씩 가보기 (MoveStep 사용)
            float retryTimeout = 2.0f;
            while (Vector3.Distance(transform.position, _targetPos) > 0.2f && retryTimeout > 0)
            {
                if (linkedCts.Token.IsCancellationRequested) break;
                
                // 장애물 체크가 포함된 MoveStep을 사용하여 조금씩 전진
                Vector3 peekPos = Vector3.MoveTowards(transform.position, _targetPos, 0.5f);
                await MoveStep(peekPos, linkedCts.Token);
                
                retryTimeout -= Time.deltaTime;
                await UniTask.Yield(linkedCts.Token);
            }
        }
        
        SetState(TamaState.Waiting);
        PlayAnimation(PlayerState.IDLE);
        CDLogger.Log($"[MoveTo] '{m_Data.Name}' 이동 종료.", CDLogType.Gameplay);
    }


    private async UniTask MoveStep(Vector3 _dest, CancellationToken _token)
    {
        float arrivalDist = 0.05f;
        
        // 이동 시작 시 MOVE 애니메이션 재생 및 방향 전환
        UpdateFacing(_dest.x - transform.position.x);
        PlayAnimation(PlayerState.MOVE);

        while (Vector3.Distance(transform.position, _dest) > arrivalDist)
        {
            if (_token.IsCancellationRequested) return;

            // 이동 시뮬레이션: 다음 위치 미리 계산
            Vector3 nextPos = Vector3.MoveTowards(transform.position, _dest, m_MoveSpeed * Time.deltaTime);
            Vector2Int nextCell = GridManager.Instance.WorldToCell(nextPos);

            // [핵심] 다음 칸이 갈 수 없는 곳이라면 즉시 이동 중단
            if (!GridManager.Instance.IsWalkable(nextCell))
            {
                CDLogger.LogWarning($"[MoveStep] '{m_Data.Name}' 장애물 발견! 이동을 중단하고 재탐색합니다. (Cell: {nextCell})");
                PlayAnimation(PlayerState.IDLE);
                await UniTask.Delay(300, cancellationToken: _token);
                break; // 현재 웨이포인트 포기 -> 루프에서 경로 재계산 유도
            }

            transform.position = nextPos;
            await UniTask.Yield(PlayerLoopTiming.Update, _token);
        }
    }

    public void SetActive(bool _active) {
        CDLogger.Log($"[TamaObject] '{m_Data.Name}' 활성화 설정: {_active}", CDLogType.Gameplay);
        gameObject.SetActive(_active);
        
        if (_active)
        {
            StopCurrentAction(); 
            m_State = TamaState.Wandering;
            RestartMainLoop(); // 활성화될 때 루프 새로 시작
        }
        else 
        {
            m_LoopCts?.Cancel(); // 비활성화될 때 루프 캔슬
            SetState(TamaState.InDungeon);
        }
    }

    private async UniTaskVoid UpdateLoop(CancellationToken _token) {
        try {
            while (!_token.IsCancellationRequested) {
                if (m_State == TamaState.Wandering) {
                    await HandleWandering(_token);
                }
                await UniTask.Yield(_token);
            }
        } catch (System.OperationCanceledException) { }
    }

    private async UniTask HandleWandering(CancellationToken _token)
    {
        Vector3 target = GetRandomWanderPos();
        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            await UniTask.Delay(1000, cancellationToken: _token);
            return;
        }

        StopCurrentAction(); 
        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        
        List<Vector3> path = Pathfinder.FindPath(transform.position, target);

        if (path != null) {
            foreach (var wp in path) {
                if (m_State != TamaState.Wandering || linkedCts.Token.IsCancellationRequested) return;
                await MoveStep(wp, linkedCts.Token);
            }
        }
        
        PlayAnimation(PlayerState.IDLE);
        int waitTime = Random.Range(1000, 3000);
        await UniTask.Delay(waitTime, cancellationToken: linkedCts.Token);
    }

    private Vector3 GetRandomWanderPos() {
        for (int i = 0; i < 15; i++) {
            Vector2Int cell = new Vector2Int(Random.Range(-10, 10), Random.Range(-10, 10));
            if (GridManager.Instance.IsWalkable(cell)) return GridManager.Instance.CellToWorld(cell);
        }
        return transform.position;
    }

    private void OnDestroy() { 
        m_LoopCts?.Cancel(); m_LoopCts?.Dispose(); 
        m_ActionCts?.Cancel(); m_ActionCts?.Dispose();
    }
}
