using UnityEngine;
using CD.Core;
using CD.Core.AI.BT;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

public class TamaBehavior
{
    private TamaObject m_Owner;
    private TamaData m_Data;

    private BTNode m_BtRoot;
    private bool m_IsActionRunning = false;
    private CancellationTokenSource m_LoopCts;

    public TamaBehavior(TamaObject _owner, TamaData _data)
    {
        m_Owner = _owner;
        m_Data = _data;

        InitBT();
        RestartLoop();
    }

    private void InitBT()
    {
        // 1. 조건 노드들
        var isHungry = new BTCondition("IsHungry", () => m_Data.GetStat(StatType.Energy).Ratio < 0.3f);
        var isTired = new BTCondition("IsTired", () => m_Data.GetStat(StatType.HP).Ratio < 0.3f);
        var isStressed = new BTCondition("IsStressed", () => m_Data.GetStat(StatType.Stress).Ratio > 0.7f);
        var needMarket = new BTCondition("NeedMarket", () => 
            (m_Data.CurrentWeight / m_Data.WeightCapacity > 0.8f) || m_Data.Debt > 0);

        // 2. 액션 노드들 (건물 찾기 및 이용)
        var goToRestaurant = new BTAction("GoToRestaurant", () => TryUseBuilding(BuildingInteractionType.Eat));
        var goToInn = new BTAction("GoToInn", () => TryUseBuilding(BuildingInteractionType.Rest));
        var goToPub = new BTAction("GoToPub", () => TryUseBuilding(BuildingInteractionType.Play));
        var goToMarket = new BTAction("GoToMarket", () => TryUseBuilding(BuildingInteractionType.Market));
        var goToForge = new BTAction("GoToForge", () => TryUseBuilding(BuildingInteractionType.Work));

        var collectLootAction = new BTAction("CollectLoot", () => TryCollectLoot());

        var wanderAction = new BTAction("Wander", () => {
            if (m_IsActionRunning) return BTStatus.Running;
            ExecuteWanderAction().Forget();
            return BTStatus.Running;
        });

        // [추가] 룬 최적화 액션 (즉시 실행)
        var optimizeRuneAction = new BTAction("OptimizeRune", () => {
            RuneEvaluationUtil.OptimizeRunes(m_Data);
            return BTStatus.Failure; // 다음 행동으로 넘어가기 위해 Failure
        });

        // [추가] 룬 자율 매각 로직 (시장에서 실행)
        var cleanUpRuneAction = new BTAction("CleanUpRune", () => {
            RuneEvaluationUtil.CleanUpTrashRunes(m_Data);
            return BTStatus.Success;
        });

        // [추가] 룬 자율 강화 액션 (대장간에서 대장장이와 상호작용)
        var selfEnhanceAction = new BTAction("SelfEnhanceRune", () => {
            var buildings = Object.FindObjectsByType<BuildingObject>(FindObjectsSortMode.None);
            BuildingObject forge = buildings.FirstOrDefault(b => 
                !b.IsPreview && b.BuildingData?.SettingData?.InteractionType == BuildingInteractionType.Work);

            if (forge != null)
            {
                var blacksmiths = Object.FindObjectsByType<TamaObject>(FindObjectsSortMode.None);
                var workingBlacksmith = blacksmiths.FirstOrDefault(t => 
                    t.Data.JobType == JobType.Blacksmith && 
                    Vector3.Distance(t.transform.position, forge.transform.position) < 2.0f);

                if (workingBlacksmith != null)
                {
                    RuneEvaluationUtil.TrySelfEnhanceRune(m_Owner, workingBlacksmith);
                    return BTStatus.Success;
                }
            }
            return BTStatus.Failure; 
        });

        // 3. 트리 조립
        m_BtRoot = new BTSelector("TamaRoot")
            .AddChild(new BTSequence("EatSequence").AddChild(isHungry).AddChild(goToRestaurant))
            .AddChild(new BTSequence("RestSequence").AddChild(isTired).AddChild(goToInn))
            .AddChild(new BTSequence("RelaxSequence").AddChild(isStressed).AddChild(goToPub))
            .AddChild(new BTSequence("MarketSequence")
                .AddChild(needMarket)
                .AddChild(goToMarket)
                .AddChild(cleanUpRuneAction))
            .AddChild(new BTSequence("EnhanceSequence")
                .AddChild(new BTCondition("WantsToEnhance", () => m_Data.Gold > 10000))
                .AddChild(goToForge)
                .AddChild(selfEnhanceAction))
            .AddChild(optimizeRuneAction)
            .AddChild(collectLootAction)
            .AddChild(wanderAction);
    }

    private BTStatus TryCollectLoot()
    {
        if (m_IsActionRunning) return BTStatus.Running;

        // 주변 아이템 탐색
        float searchRange = m_Data.GetStatValue(StatType.SearchRange);
        var loots = Object.FindObjectsByType<LootItemObject>(FindObjectsSortMode.None);
        
        LootItemObject nearest = null;
        float minDist = searchRange;

        foreach (var loot in loots)
        {
            float dist = Vector3.Distance(m_Owner.transform.position, loot.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = loot;
            }
        }

        if (nearest != null)
        {
            ExecuteCollection(nearest).Forget();
            return BTStatus.Running;
        }

        return BTStatus.Failure;
    }

    private async UniTaskVoid ExecuteCollection(LootItemObject _item)
    {
        m_IsActionRunning = true;
        await m_Owner.CollectItem(_item, m_LoopCts.Token);
        m_IsActionRunning = false;
    }

    private BTStatus TryUseBuilding(BuildingInteractionType _type)
    {
        if (m_IsActionRunning) return BTStatus.Running;

        // 1. 해당 타입의 모든 건물 찾기
        var buildings = Object.FindObjectsByType<BuildingObject>(FindObjectsSortMode.None);
        BuildingObject targetBuilding = null;
        float minDist = float.MaxValue;

        foreach (var b in buildings)
        {
            // [수정] 배치 중인 프리뷰이거나, 아직 데이터가 초기화되지 않은 건물은 무시 (NRE 방지)
            if (b.IsPreview || b.BuildingData == null || b.BuildingData.SettingData == null) continue;

            if (b.BuildingData.SettingData.InteractionType != _type) continue;

            // [추가] 입구가 막혀있는지 사전 체크 (끼임 방지)
            Vector2Int bCell = GridManager.Instance.WorldToCell(b.transform.position);
            Vector2Int entrance = GridManager.Instance.GetNearestWalkableCell(bCell, 3);
            if (entrance == bCell) continue; // 주변에 밟을 수 있는 땅이 아예 없음

            float dist = Vector3.Distance(m_Owner.transform.position, b.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                targetBuilding = b;
            }
        }

        if (targetBuilding != null)
        {
            ExecuteBuildingInteraction(targetBuilding).Forget();
            return BTStatus.Running;
        }

        return BTStatus.Failure;
    }

    private async UniTaskVoid ExecuteBuildingInteraction(BuildingObject _building)
    {
        m_IsActionRunning = true;
        
        // [수정] 하드코딩된 텍스트를 로컬라이징 키로 교체
        string interactionKey = _building.BuildingData.SettingData.InteractionType switch
        {
            BuildingInteractionType.Eat => "Interaction_Eat",
            BuildingInteractionType.Rest => "Interaction_Rest",
            BuildingInteractionType.Play => "Interaction_Play",
            BuildingInteractionType.Market => "Interaction_Market",
            BuildingInteractionType.Work => "Interaction_Work",
            _ => "Interaction_Default"
        };
        m_Owner.ShowBubbleText(LocalizingManager.Instance.GetText(LocalizationCategory.TamaBubble, interactionKey));

        await m_Owner.InteractWithBuilding(_building, m_LoopCts.Token);
        m_IsActionRunning = false;
    }

    private async UniTaskVoid ExecuteWanderAction()
    {
        m_IsActionRunning = true;
        
        // 방황 중 가끔 무작위 대사 (25% 확률)
        if (UnityEngine.Random.Range(0, 100) < 25)
        {
            int randIdx = UnityEngine.Random.Range(1, 9); // 1~8번 대사 중 선택
            string chatterKey = $"Wander_{randIdx}";
            m_Owner.ShowBubbleText(LocalizingManager.Instance.GetText(LocalizationCategory.TamaBubble, chatterKey));
        }

        await m_Owner.HandleWandering(m_LoopCts.Token);
        m_IsActionRunning = false;
    }

    public void RestartLoop()
    {
        StopLoop();
        m_LoopCts = new CancellationTokenSource();
        UpdateLoop(m_LoopCts.Token).Forget();
    }

    public void StopLoop()
    {
        m_LoopCts?.Cancel();
        m_LoopCts?.Dispose();
        m_LoopCts = null;
        m_IsActionRunning = false;
    }

    private async UniTaskVoid UpdateLoop(CancellationToken _token)
    {
        try
        {
            while (!_token.IsCancellationRequested)
            {
                // [수정] 오직 Wandering 상태일 때만 BT가 자율적인 판단을 내림
                // MovingToGate, InDungeon, Interacting 상태일 때는 외부 명령을 따르도록 BT 정지
                if (m_Owner != null && m_Owner.State == TamaState.Wandering)
                {
                    m_BtRoot?.Tick();
                }
                await UniTask.Delay(500, cancellationToken: _token);
            }
        }
        catch (System.OperationCanceledException) { }
    }

    public void Dispose()
    {
        StopLoop();
    }
}
