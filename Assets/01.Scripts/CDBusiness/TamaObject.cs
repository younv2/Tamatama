using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using System;

public class TamaObject : MonoBehaviour
{
    private TamaData m_Data;
    public TamaData Data => m_Data;
    
    private SPUM_Costume m_Costume;
    private SPUM_Prefabs m_Prefabs;
    private TamaBehavior m_Behavior;
    public TamaBehavior Behavior => m_Behavior;
    private TamaBubble m_Bubble;

    private CancellationTokenSource m_ActionCts; // 개별 이동/대기 액션용

    private float m_MoveSpeed = 3.0f; 
    private TamaState m_State = TamaState.Wandering;
    public TamaState State => m_State;

    private float m_TamaScale = 1.3f;

    private float m_StatUpdateTimer = 0f;
    private const float STAT_UPDATE_INTERVAL = 1.0f;

    // [고립 방지]
    private Vector3 m_LastPosition;
    private float m_StuckCheckTimer = 0f;
    private const float STUCK_TIME_LIMIT = 3.0f; // 3초간 이동 없으면 고립으로 간주

    public void Init(TamaData _data)
    {
        m_Data = _data;
        m_Costume = GetComponentInChildren<SPUM_Costume>();
        m_Prefabs = GetComponentInChildren<SPUM_Prefabs>();
        
        // [수정] 비활성화된 오브젝트도 찾을 수 있도록 true 인자 추가
        m_Bubble = GetComponentInChildren<TamaBubble>(true);
        
        if (m_Bubble == null)
        {
            CDLogger.LogWarning($"[TamaObject] '{m_Data.Name}' : 자식 오브젝트에서 TamaBubble을 찾을 수 없습니다! 프리팹 구성을 확인하세요.");
        }

        // 골드 변경 이벤트 구독
        m_Data.OnGoldChanged -= OnGoldChanged;
        m_Data.OnGoldChanged += OnGoldChanged;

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

    public void ShowBubbleText(string _message)
    {
        if (m_Bubble != null) m_Bubble.ShowText(_message);
    }

    public async UniTask ShowBubbleIcon(string _iconPath)
    {
        if (m_Bubble == null) return;
        
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_iconPath);
        if (sprite != null) m_Bubble.ShowIcon(sprite);
    }

    private void Update()
    {
        // 1. 1초마다 스탯 업데이트 및 고립 상태 체크 수행
        m_StatUpdateTimer += Time.deltaTime;
        if (m_StatUpdateTimer >= STAT_UPDATE_INTERVAL)
        {
            m_StatUpdateTimer = 0f;
            
            // 업무 중 상태 정의: 상호작용 중이거나 던전에 있거나 (추후 직업 활동 추가 시 확장)
            bool isWorking = (m_State == TamaState.Interacting || m_State == TamaState.InDungeon);
            m_Data.UpdateStatsOverTime(STAT_UPDATE_INTERVAL, isWorking);

            // [추가] 고립 체크
            CheckStuck();
        }
    }

    private void CheckStuck()
    {
        if (m_State == TamaState.InDungeon || m_State == TamaState.PickedUp) return;

        // 상황 1: 현재 밟고 있는 곳이 건물이 들어서서 못 지나가는 곳이 된 경우
        Vector2Int currentCell = GridManager.Instance.WorldToCell(transform.position);
        if (!GridManager.Instance.IsWalkable(currentCell))
        {
            RecoverFromStuck();
            return;
        }

        // 상황 2: 이동 중인데 일정 시간 동안 위치 변화가 없는 경우
        if (m_State == TamaState.MovingToGate || m_State == TamaState.Wandering)
        {
            float distMoved = Vector3.Distance(transform.position, m_LastPosition);
            if (distMoved < 0.1f)
            {
                m_StuckCheckTimer += STAT_UPDATE_INTERVAL;
                if (m_StuckCheckTimer >= STUCK_TIME_LIMIT)
                {
                    RecoverFromStuck();
                }
            }
            else
            {
                m_StuckCheckTimer = 0f;
            }
            m_LastPosition = transform.position;
        }
        else
        {
            m_StuckCheckTimer = 0f;
        }
    }

    private void RecoverFromStuck()
    {
        Vector2Int currentCell = GridManager.Instance.WorldToCell(transform.position);
        Vector2Int safeCell = GridManager.Instance.GetNearestWalkableCell(currentCell, 10);
        
        CDLogger.LogWarning($"[Stuck] '{m_Data.Name}' 고립 감지! {currentCell} -> {safeCell}로 긴급 탈출", CDLogType.Gameplay);
        
        transform.position = GridManager.Instance.CellToWorld(safeCell);
        m_StuckCheckTimer = 0f;
        
        // 현재 진행 중인 모든 액션 취소 후 AI 루프 재개
        StopCurrentAction();
        SetState(TamaState.Wandering);
        m_Behavior?.RestartLoop();
    }

    private void OnGoldChanged(long _amount)
    {
        if (FloatingTextManager.Instance != null)
        {
            FloatingTextManager.Instance.ShowGold(transform.position, _amount);
        }
    }

    public void OnPickedUp()
    {
        StopCurrentAction();
        SetState(TamaState.PickedUp);
        PlayAnimation(PlayerState.DEBUFF); // 매달린 연출용 (나중에 수정 가능)
        m_Behavior?.StopLoop();
        
        // 클릭 시 약간 위로 뜨는 효과
        m_Prefabs.transform.localPosition = new Vector3(0, 0.5f, 0);
    }

    public void OnDropped(Vector3 _dropPos)
    {
        // 1. 상태 및 애니메이션 초기화
        SetState(TamaState.Wandering);
        PlayAnimation(PlayerState.IDLE);
        if (m_Prefabs != null) m_Prefabs.transform.localPosition = Vector3.zero;

        // 2. 드롭 위치의 엔티티 및 안전한 안착 지점 확인
        Vector2Int dropCell = GridManager.Instance.WorldToCell(_dropPos);
        
        // 건물에 갇힘 방지를 위해 반경을 넉넉히 잡고 안전 위치 검색
        Vector2Int safeCell = GridManager.Instance.GetNearestWalkableCell(dropCell, 10);
        Vector3 finalPos = GridManager.Instance.CellToWorld(safeCell);
        
        transform.position = finalPos;

        // 3. 해당 위치에 상호작용 가능한 건물이 있는지 확인
        var entity = GridManager.Instance.GetEntityAt(dropCell);

        if (entity is BuildingObject building && building.BuildingData.SettingData.InteractionType != BuildingInteractionType.None)
        {
            CDLogger.Log($"[TamaObject] Dropped on building: {building.EntityId}. Snapping to {safeCell} and starting interaction.", CDLogType.Gameplay);
            // OnDropped에서 호출할 때는 별도의 취소 토큰 없이 실행 (내부에서 m_ActionCts로 관리)
            InteractWithBuilding(building, default).Forget();
        }
        else
        {
            m_Behavior?.RestartLoop();
        }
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
        m_State = _state;
    }

    public void StopCurrentAction()
    {
        m_ActionCts?.Cancel();
        m_ActionCts?.Dispose();
        m_ActionCts = new CancellationTokenSource();
    }

    public async UniTask MoveToAsync(Vector3 _targetPos, CancellationToken _token, bool _stopCurrent = true)
    {
        if (_stopCurrent) StopCurrentAction(); 
        SetState(TamaState.MovingToGate);
        
        // 인자로 받은 토큰과 현재 오브젝트의 액션 토큰을 병합
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        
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
        
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        var activeToken = linkedCts.Token;

        // 1. 건물 주변의 이동 가능한 셀 찾기 (입구 찾기 반경 확장)
        Vector2Int buildingCell = GridManager.Instance.WorldToCell(_building.transform.position);
        Vector2Int targetCell = GridManager.Instance.GetNearestWalkableCell(buildingCell, 5);
        Vector3 targetPos = GridManager.Instance.CellToWorld(targetCell);

        CDLogger.Log($"[Interact] '{m_Data.Name}' : {_building.BuildingData.SettingData.Id}으로 이동 시작. (Target: {targetCell})", CDLogType.Gameplay);

        // 2. 건물 앞으로 이동 (이미 위에서 Stop했으므로 _stopCurrent는 false)
        await MoveToAsync(targetPos, activeToken, false);
        
        if (activeToken.IsCancellationRequested) return;

        if (Vector3.Distance(transform.position, targetPos) > 0.5f)
        {
            CDLogger.LogWarning($"[Interact] '{m_Data.Name}' : 건물에 도달하지 못했습니다.");
            SetState(TamaState.Wandering);
            m_Behavior?.RestartLoop();
            return;
        }

        // 3. 상호작용 연출
        PlayAnimation(PlayerState.IDLE);
        UpdateFacing(_building.transform.position.x - transform.position.x);
        
        // 상호작용 종류에 따른 메시지 연출
        string interactionMsg = _building.BuildingData.SettingData.InteractionType switch
        {
            BuildingInteractionType.Eat => "냠냠... 맛있다!",
            BuildingInteractionType.Rest => "하암~ 잘 자요.",
            BuildingInteractionType.Play => "오예! 너무 신나!",
            BuildingInteractionType.Market => "물건 좀 정리해볼까?",
            _ => "상호작용 중..."
        };
        CDLogger.Log($"[Action] '{m_Data.Name}' : {interactionMsg}", CDLogType.Gameplay);
        
        // [추가] 실제로 도착해서 행동할 때 말풍선 띄우기
        ShowBubbleText(interactionMsg);

        // [신규] 시장 상호작용: 인벤토리의 모든 아이템 판매
        if (_building.BuildingData.SettingData.InteractionType == BuildingInteractionType.Market)
        {
            if (m_Data.Inventory.Count > 0)
            {
                CDLogger.Log($"[Market] '{m_Data.Name}' : 시장에서 물건 정리를 시작합니다.", CDLogType.Gameplay);
                
                // 리스트를 복사하여 순회하며 판매 (리스트 수정 대응)
                var itemsToSell = new List<BaseInventoryItemData>(m_Data.Inventory);
                foreach (var item in itemsToSell)
                {
                    EconomySystem.SellToMarket(m_Data, item);
                }
            }
            else
            {
                CDLogger.Log($"[Market] '{m_Data.Name}' : 팔 물건이 없지만 시장을 구경합니다.", CDLogType.Gameplay);
            }
        }

        // 4. 서비스 선택 및 비용 지불
        var selectedService = m_Data.SelectBestService(_building.BuildingData.SettingData);
        if (selectedService != null)
        {
            if (selectedService.Cost.TryGetValue(GlobalData.ID.Gold, out float goldCost))
            {
                long cost = (long)goldCost;
                if (!m_Data.PayGold(cost))
                {
                    CDLogger.Log($"[Interact] '{m_Data.Name}' : 골드 부족 ({selectedService.Id}). 상호작용을 중단합니다.", CDLogType.Gameplay);
                    
                    string noMoneyMsg = LocalizingManager.Instance.GetText(LocalizationCategory.TamaBubble, "NoMoney");
                    ShowBubbleText(noMoneyMsg);

                    await UniTask.Delay(1000, cancellationToken: activeToken);
                    SetState(TamaState.Wandering);
                    m_Behavior?.RestartLoop();
                    return;
                }
            }
        }
        
        await UniTask.Delay(2000, cancellationToken: activeToken);
        if (activeToken.IsCancellationRequested) return;

        // 5. 효과 적용 (효율 계산 포함)
        if (selectedService != null)
        {
            float efficiency = m_Data.GetServiceEfficiency(selectedService);
            foreach (var effect in selectedService.Effects)
            {
                if (Enum.TryParse(effect.Key, out StatType statType))
                {
                    var stat = m_Data.GetStat(statType);
                    
                    // [수정] Stress는 최대치가 고정이므로 레벨 패널티(Efficiency) 적용
                    // HP/Energy는 최대치가 성장하므로 자연적인 효율 저하 유도 (패널티 미적용)
                    float applyValue = (statType == StatType.Stress) ? effect.Value * efficiency : effect.Value;
                    
                    stat.CurrentValue = Mathf.Clamp(stat.CurrentValue + applyValue, 0, stat.MaxValue);
                    
                    CDLogger.Log($"[Interact] '{m_Data.Name}' : {statType} 적용 (Value: {effect.Value}, Applied: {applyValue:F1})", CDLogType.Gameplay);
                }
            }
        }

        SetState(TamaState.Wandering);
        m_Behavior?.RestartLoop(); // 행동 종료 후 AI 루프 재개
    }

    public async UniTask CollectItem(LootItemObject _item, CancellationToken _token)
    {
        if (_item == null) return;

        StopCurrentAction();
        SetState(TamaState.Interacting);
        
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        var activeToken = linkedCts.Token;

        Vector2Int itemCell = GridManager.Instance.WorldToCell(_item.transform.position);
        Vector3 targetPos = GridManager.Instance.CellToWorld(itemCell);

        await MoveToAsync(targetPos, activeToken, false);

        if (activeToken.IsCancellationRequested) return;

        if (Vector3.Distance(transform.position, targetPos) < 0.5f)
        {
            _item.OnCollect(this);
        }

        await UniTask.Delay(500, cancellationToken: activeToken);
        SetState(TamaState.Wandering);
        m_Behavior?.RestartLoop(); // 행동 종료 후 AI 루프 재개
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
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_token, m_ActionCts.Token);
        var activeToken = linkedCts.Token;

        List<Vector3> path = Pathfinder.FindPath(transform.position, target);

        if (path != null) {
            foreach (var wp in path) {
                if (m_State != TamaState.Wandering || activeToken.IsCancellationRequested) return;
                await MoveStep(wp, activeToken);
            }
        }
        
        PlayAnimation(PlayerState.IDLE);
        await UniTask.Delay(UnityEngine.Random.Range(1000, 3000), cancellationToken: activeToken);
    }

    private Vector3 GetRandomWanderPos() {
        Vector2Int currentCell = GridManager.Instance.WorldToCell(transform.position);
        
        // 현재 위치 근처 (반경 5칸)에서 랜덤한 위치 선택
        for (int i = 0; i < 15; i++) {
            Vector2Int offset = new Vector2Int(UnityEngine.Random.Range(-5, 6), UnityEngine.Random.Range(-5, 6));
            Vector2Int cell = currentCell + offset;
            
            if (GridManager.Instance.IsWalkable(cell)) return GridManager.Instance.CellToWorld(cell);
        }
        
        // 근처에서 못찾으면 그냥 제자리 (또는 제자리 근처 안전한 곳)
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
        if (m_Data != null) m_Data.OnGoldChanged -= OnGoldChanged;
        m_Behavior?.Dispose();
        m_ActionCts?.Cancel(); m_ActionCts?.Dispose();
    }
}
