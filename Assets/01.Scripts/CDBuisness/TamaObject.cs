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

    private SpriteRenderer m_Renderer;
    private CancellationTokenSource m_LoopCts;   // 메인 루프용
    private CancellationTokenSource m_ActionCts; // 개별 이동/대기 액션용

    private float m_MoveSpeed = 3.0f; 
    private TamaState m_State = TamaState.Wandering;

    public void Init(TamaData _data)
    {
        m_Data = _data;
        m_Renderer = gameObject.GetOrAddComponent<SpriteRenderer>();
        m_Renderer.sprite = CreatePlaceholderSprite();
        m_Renderer.color = GetColorByRace(_data.RaceType);
        transform.localScale = Vector3.one * 50f;

        // 초기 루프 시작
        RestartMainLoop();
        
        CDLogger.Log($"[TamaObject] '{m_Data.Name}' 초기화 완료. 위치: {transform.position}", CDLogType.System);
    }

    private Sprite CreatePlaceholderSprite() {
        Texture2D tex = new Texture2D(1, 1); tex.SetPixel(0, 0, Color.white); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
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
        CDLogger.Log($"[TamaObject] '{m_Data.Name}' 메인 루프 (재)시작.", CDLogType.System);
    }

    private void StopCurrentAction()
    {
        m_ActionCts?.Cancel();
        m_ActionCts?.Dispose();
        m_ActionCts = new CancellationTokenSource();
    }

    public async UniTask MoveToAsync(Vector3 _targetPos, CancellationToken _token)
    {
        StopCurrentAction(); 
        SetState(TamaState.MovingToGate);
        
        CDLogger.Log($"[MoveTo] '{m_Data.Name}' 목적지 설정: {_targetPos}", CDLogType.Gameplay);

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        
        List<Vector3> path = Pathfinder.FindPath(transform.position, _targetPos);
        
        if (path != null) {
            foreach (var wp in path) {
                if (linkedCts.Token.IsCancellationRequested) break;
                await MoveStep(wp, linkedCts.Token);
            }
        }
        else {
            CDLogger.LogWarning($"[MoveTo] '{m_Data.Name}' 경로 검색 실패. 직선 이동 시도.");
            await MoveStep(_targetPos, linkedCts.Token);
        }
        
        transform.position = _targetPos;
        SetState(TamaState.Waiting);
        CDLogger.Log($"[MoveTo] '{m_Data.Name}' 도착 완료.", CDLogType.Gameplay);
    }

    private async UniTask MoveStep(Vector3 _dest, CancellationToken _token)
    {
        float arrivalDist = 0.05f;
        while (Vector3.Distance(transform.position, _dest) > arrivalDist)
        {
            if (_token.IsCancellationRequested) return;

            Vector3 nextPos = Vector3.MoveTowards(transform.position, _dest, m_MoveSpeed * Time.deltaTime);
            
            if (GridManager.Instance.IsWalkable(GridManager.Instance.WorldToCell(nextPos)))
            {
                transform.position = nextPos;
            }
            else
            {
                // 장애물 발견 시 0.5초 대기 후 시도 (버벅임 방지)
                await UniTask.Delay(500, cancellationToken: _token);
                break; 
            }

            m_Renderer.sortingOrder = -Mathf.RoundToInt(transform.position.y * 10);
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
        CDLogger.Log($"[TamaObject] '{m_Data.Name}' 메인 루프가 정상 종료되었습니다.", CDLogType.System);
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
        
        CDLogger.Log($"[Wandering] '{m_Data.Name}' 새로운 목적지 탐색: {target}", CDLogType.Gameplay);
        List<Vector3> path = Pathfinder.FindPath(transform.position, target);

        if (path != null) {
            foreach (var wp in path) {
                if (m_State != TamaState.Wandering || linkedCts.Token.IsCancellationRequested) return;
                await MoveStep(wp, linkedCts.Token);
            }
        }
        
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
