using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using System;

public enum TamaState { Wandering, MovingToGate, InDungeon, Waiting, Interacting }

public class TamaObject : MonoBehaviour
{
    private TamaData m_Data;
    public TamaData Data => m_Data;
    
    private SPUM_Costume m_Costume;
    private SPUM_Prefabs m_Prefabs;
    private TamaBehavior m_Behavior;

    private CancellationTokenSource m_ActionCts; // 개별 이동/대기 액션용

    private float m_MoveSpeed = 3.0f; 
    private TamaState m_State = TamaState.Wandering;
    public TamaState State => m_State;

    private float m_TamaScale = 1.3f;

    public void Init(TamaData _data)
    {
        m_Data = _data;
        m_Costume = GetComponentInChildren<SPUM_Costume>();
        m_Prefabs = GetComponentInChildren<SPUM_Prefabs>();
        
        // SPUM 애니메이션 시스템 초기화
        if (m_Prefabs != null)
        {
            if (!m_Prefabs.allListsHaveItemsExist()) m_Prefabs.PopulateAnimationLists();
            m_Prefabs.OverrideControllerInit();
            PlayAnimation(PlayerState.IDLE);
            m_Prefabs.transform.localScale = new Vector3(m_TamaScale, m_TamaScale, m_TamaScale);
        }

        // 외형 적용
        if (m_Costume != null) m_Costume.SetVisualDNA(m_Data.VisualDNA).Forget();

        m_Behavior = new TamaBehavior(this, m_Data);

    }

    public void PlayAnimation(PlayerState _state, int _index = 0)
    {
        if (m_Prefabs == null) return;
        m_Prefabs.PlayAnimation(_state, _index);
    }

    public void UpdateFacing(float _moveX)
    {
        if (m_Prefabs == null || Mathf.Abs(_moveX) < 0.01f) return;
        float scaleX = _moveX > 0 ? -1f : 1f;
        m_Prefabs.transform.localScale = new Vector3(m_TamaScale * scaleX, m_TamaScale* 1, m_TamaScale* 1);
    }

    public void SetState(TamaState _state)
    {
        if (m_State == _state) return;
        CDLogger.Log($"[TamaState] '{m_Data.Name}' : {m_State} -> {_state}", CDLogType.Gameplay);
        m_State = _state;
    }

    public void StopCurrentAction()
    {
        m_ActionCts?.Cancel();
        m_ActionCts?.Dispose();
        m_ActionCts = new CancellationTokenSource();
    }

    public async UniTask MoveToAsync(Vector3 _targetPos, CancellationToken _token)
    {
        StopCurrentAction(); 
        SetState(TamaState.MovingToGate);
        
        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        List<Vector3> path = Pathfinder.FindPath(transform.position, _targetPos);
        
        if (path != null && path.Count > 0) {
            foreach (var wp in path) {
                if (linkedCts.Token.IsCancellationRequested) break;
                await MoveStep(wp, linkedCts.Token);
            }
        }
        
        SetState(TamaState.Waiting);
        PlayAnimation(PlayerState.IDLE);
    }

    public async UniTask MoveStep(Vector3 _dest, CancellationToken _token)
    {
        float arrivalDist = 0.05f;
        UpdateFacing(_dest.x - transform.position.x);
        PlayAnimation(PlayerState.MOVE);

        while (Vector3.Distance(transform.position, _dest) > arrivalDist)
        {
            if (_token.IsCancellationRequested) return;
            
            Vector3 nextPos = Vector3.MoveTowards(transform.position, _dest, m_MoveSpeed * Time.deltaTime);
            if (!GridManager.Instance.IsWalkable(GridManager.Instance.WorldToCell(nextPos)))
            {
                PlayAnimation(PlayerState.IDLE);
                await UniTask.Delay(300, cancellationToken: _token);
                break;
            }

            transform.position = nextPos;
            await UniTask.Yield(PlayerLoopTiming.Update, _token);
        }
    }

    public async UniTask InteractWithBuilding(BuildingObject _building, CancellationToken _token)
    {
        if (_building == null) return;

        StopCurrentAction();
        SetState(TamaState.Interacting);

        // 1. 건물 주변의 이동 가능한 셀 찾기
        Vector2Int buildingCell = GridManager.Instance.WorldToCell(_building.transform.position);
        Vector2Int targetCell = GridManager.Instance.GetNearestWalkableCell(buildingCell);
        Vector3 targetPos = GridManager.Instance.CellToWorld(targetCell);

        CDLogger.Log($"[Interact] '{m_Data.Name}' : {_building.Data.Id}으로 이동 시작. (Target: {targetCell})", CDLogType.Gameplay);

        // 2. 건물 앞으로 이동
        await MoveToAsync(targetPos, _token);
        
        if (_token.IsCancellationRequested) return;

        // 도착 후 거리 체크 (너무 멀면 실패 처리)
        if (Vector3.Distance(transform.position, targetPos) > 0.5f)
        {
            CDLogger.LogWarning($"[Interact] '{m_Data.Name}' : 건물에 도달하지 못했습니다.");
            SetState(TamaState.Wandering);
            return;
        }

        // 3. 상호작용 연출 (IDLE 애니메이션으로 잠시 대기)
        PlayAnimation(PlayerState.IDLE);
        UpdateFacing(_building.transform.position.x - transform.position.x); // 건물을 바라보게 함
        
        // [추가] 상호작용 종류에 따른 간단한 로그 연출
        string interactionMsg = _building.Data.InteractionType switch
        {
            BuildingInteractionType.Eat => "냠냠...",
            BuildingInteractionType.Rest => "휴식...",
            BuildingInteractionType.Play => "룰루~",
            _ => "상호작용 중..."
        };
        CDLogger.Log($"[Action] '{m_Data.Name}' : {interactionMsg}", CDLogType.Gameplay);

        await UniTask.Delay(2000, cancellationToken: _token);

        // 4. 효과 적용 (다중 효과 지원)
        foreach (var effect in _building.Data.InteractionEffects)
        {
            if (Enum.TryParse(effect.Key, out StatType statType))
            {
                var stat = m_Data.GetStat(statType);
                float prev = stat.CurrentValue;
                stat.CurrentValue = Mathf.Clamp(stat.CurrentValue + effect.Value, 0, stat.MaxValue);
                CDLogger.Log($"[Interact] '{m_Data.Name}' 효과 적용: {statType} ({prev} -> {stat.CurrentValue})", CDLogType.Gameplay);
            }
        }

        // 5. 비용 지불 (다중 재화 지원 - 우선 Gold만 예시로 처리)
        foreach (var cost in _building.Data.UsageCost)
        {
            if (cost.Key.ToLower() == "gold")
            {
                // DataManager.Instance.PlayerData.Gold -= (int)cost.Value;
            }
        }

        SetState(TamaState.Wandering);
    }

    public async UniTask CollectItem(LootItemObject _item, CancellationToken _token)
    {
        if (_item == null) return;

        StopCurrentAction();
        SetState(TamaState.Interacting);

        Vector2Int itemCell = GridManager.Instance.WorldToCell(_item.transform.position);
        Vector3 targetPos = GridManager.Instance.CellToWorld(itemCell);

        CDLogger.Log($"[Collect] '{m_Data.Name}' : '{_item.ItemData.Id}' 수집 이동 시작.", CDLogType.Gameplay);

        // 아이템 위치로 이동
        await MoveToAsync(targetPos, _token);

        if (_token.IsCancellationRequested) return;

        // 아이템 수집 시도
        if (Vector3.Distance(transform.position, targetPos) < 0.5f)
        {
            _item.OnCollect(this);
        }

        await UniTask.Delay(500, cancellationToken: _token);
        SetState(TamaState.Wandering);
    }

    public async UniTask HandleWandering(CancellationToken _token)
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
        await UniTask.Delay(UnityEngine.Random.Range(1000, 3000), cancellationToken: linkedCts.Token);
    }

    private Vector3 GetRandomWanderPos() {
        for (int i = 0; i < 15; i++) {
            Vector2Int cell = new Vector2Int(UnityEngine.Random.Range(-10, 10), UnityEngine.Random.Range(-10, 10));
            if (GridManager.Instance.IsWalkable(cell)) return GridManager.Instance.CellToWorld(cell);
        }
        return transform.position;
    }

    public void SetActive(bool _active) {
        gameObject.SetActive(_active);
        if (_active) {
            StopCurrentAction(); 
            m_State = TamaState.Wandering;
            m_Behavior?.RestartLoop();
        } else {
            m_Behavior?.StopLoop();
            SetState(TamaState.InDungeon);
        }
    }

    private void OnDestroy() { 
        m_Behavior?.Dispose();
        m_ActionCts?.Cancel(); m_ActionCts?.Dispose();
    }
}
