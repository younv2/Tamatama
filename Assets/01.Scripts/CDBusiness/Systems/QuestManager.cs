using System;
using System.Collections.Generic;
using System.Linq;
using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class QuestManager : Singleton<QuestManager>, IInitializable
{
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    private QuestSettingDataElement m_ActiveQuest;
    public QuestSettingDataElement ActiveQuest => m_ActiveQuest;

    public Action<QuestSettingDataElement> OnQuestActivated;
    public Action<QuestSettingDataElement, int> OnQuestProgressUpdated;
    public Action<QuestSettingDataElement> OnQuestCompleted;

    public async UniTask InitAsync()
    {
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

        EnsureIntegrity();
        LoadActiveQuest();
        SubscribeEvents();

        m_IsInit = true;
        
        // 메인 퀘스트가 하나도 없으면 첫 퀘스트 시작
        if (m_ActiveQuest == null)
        {
            StartNextMainQuest();
        }

        await UniTask.CompletedTask;
    }

    private void EnsureIntegrity()
    {
        var playerData = DataManager.Instance.PlayerData;
        bool isChanged = false;

        // 1. 현재 활성 퀘스트의 선행 퀘스트들 체크
        if (!string.IsNullOrEmpty(playerData.ActiveQuestId))
        {
            if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(playerData.ActiveQuestId, out var activeQuest))
            {
                if (CheckAndAddPredecessors(activeQuest.PrevQuestId)) isChanged = true;
            }
        }

        // 2. 완료 목록에 있는 퀘스트들의 선행 퀘스트들 체크
        var completedIds = playerData.CompletedQuestIds.ToList();
        foreach (var id in completedIds)
        {
            if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(id, out var q))
            {
                if (CheckAndAddPredecessors(q.PrevQuestId)) isChanged = true;
            }
        }

        if (isChanged)
        {
            CDLogger.Log("[Quest] 데이터 정합성 체크: 누락된 선행 퀘스트들을 완료 목록에 추가했습니다.", CDLogType.System);
            DataManager.Instance.SaveData();
        }
    }

    private bool CheckAndAddPredecessors(string _prevQuestId)
    {
        if (string.IsNullOrEmpty(_prevQuestId)) return false;

        bool isChanged = false;
        if (!DataManager.Instance.PlayerData.CompletedQuestIds.Contains(_prevQuestId))
        {
            DataManager.Instance.PlayerData.CompletedQuestIds.Add(_prevQuestId);
            isChanged = true;
        }

        if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(_prevQuestId, out var prevQuest))
        {
            if (CheckAndAddPredecessors(prevQuest.PrevQuestId)) isChanged = true;
        }

        return isChanged;
    }

    /// <summary>
    /// 특정 퀘스트가 완료되었는지 확인합니다. (후속 퀘스트가 활성/완료 상태인 경우 포함)
    /// </summary>
    public bool IsQuestCompleted(string _questId)
    {
        if (string.IsNullOrEmpty(_questId)) return true;

        var playerData = DataManager.Instance.PlayerData;
        if (playerData.CompletedQuestIds.Contains(_questId)) return true;

        // 현재 활성 퀘스트의 선행인지 확인
        if (IsPredecessor(_questId, playerData.ActiveQuestId)) return true;

        // 완료 목록 중 하나의 선행인지 확인
        foreach (var id in playerData.CompletedQuestIds)
        {
            if (IsPredecessor(_questId, id)) return true;
        }

        return false;
    }

    private bool IsPredecessor(string _targetId, string _currentId)
    {
        if (string.IsNullOrEmpty(_currentId)) return false;

        if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(_currentId, out var quest))
        {
            if (quest.PrevQuestId == _targetId) return true;
            return IsPredecessor(_targetId, quest.PrevQuestId);
        }

        return false;
    }

    private void LoadActiveQuest()
    {
        string questId = DataManager.Instance.PlayerData.ActiveQuestId;
        if (string.IsNullOrEmpty(questId)) return;

        if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(questId, out var quest))
        {
            m_ActiveQuest = quest;

            // [추가] 만약 현재 퀘스트가 이미 완료 목록에 있다면, 
            // (연출 도중 게임을 껐거나 정합성 체크로 인해 완료 처리된 경우) 
            // 즉시 다음 퀘스트로 넘어가도록 처리
            if (DataManager.Instance.PlayerData.CompletedQuestIds.Contains(questId))
            {
                CDLogger.Log($"[Quest] 활성 퀘스트({questId})가 이미 완료 상태입니다. 다음 퀘스트를 탐색합니다.", CDLogType.System);
                StartNextMainQuest();
            }
        }
    }

    private void SubscribeEvents()
    {
        // 다양한 게임 내 이벤트를 구독하여 퀘스트 진척도 갱신
        EventBus.Subscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        EventBus.Subscribe<HatchCompleteEvent>(OnHatchCompleted);
        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        EventBus.Subscribe<DungeonClearEvent>(OnDungeonCleared);
        // 필요에 따라 던전 클리어 등 추가 가능
    }

    public void StartNextMainQuest()
    {
        var allQuests = DataManager.Instance.GameData.QuestSettingData.QuestDatas;
        QuestSettingDataElement nextQuest = null;

        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id))
        {
            if (m_ActiveQuest == null)
            {
                // 첫 번째 퀘스트 (PrevQuestId가 없는 것)
                nextQuest = allQuests.FirstOrDefault(q => string.IsNullOrEmpty(q.PrevQuestId));
            }
            else
            {
                // 현재 완료된 퀘스트의 다음 퀘스트 찾기
                nextQuest = allQuests.FirstOrDefault(q => q.PrevQuestId == m_ActiveQuest.Id);
            }
        }

        if (nextQuest != null)
        {
            ActivateQuest(nextQuest);
        }
    }

    private void ActivateQuest(QuestSettingDataElement _quest)
    {
        m_ActiveQuest = _quest;
        DataManager.Instance.PlayerData.ActiveQuestId = _quest.Id;
        DataManager.Instance.PlayerData.QuestProgress = 0;
        DataManager.Instance.SaveData();

        OnQuestActivated?.Invoke(_quest);
        EventBus.Publish(new QuestActivatedEvent { QuestId = _quest.Id });
        CDLogger.Log($"[Quest] 퀘스트 활성화: {_quest.Id}", CDLogType.Gameplay);

        // 시작 다이얼로그가 있으면 재생
        if (!string.IsNullOrEmpty(_quest.StartDialogId))
        {
            DialogueManager.Instance.StartDialogue(_quest.StartDialogId);
        }
        
        // 즉시 달성 여부 체크 (이미 조건을 만족했을 경우)
        CheckProgress();
    }

    private void CheckProgress()
    {
        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id)) return;

        // 현재 퀘스트 타입에 따라 실시간 진척도 재계산
        int currentCount = 0;
        switch (m_ActiveQuest.Type)
        {
            case QuestType.Build:
                currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == m_ActiveQuest.TargetParam);
                break;
            case QuestType.Hatch:
                // 부화는 누적 횟수이므로 저장된 진행도를 그대로 사용
                currentCount = DataManager.Instance.PlayerData.QuestProgress;
                break;
            case QuestType.Population:
                currentCount = DataManager.Instance.PlayerData.Characters.Count;
                break;
            case QuestType.CollectItem:
                currentCount = (int)PlayerInventoryUtil.GetItemCount(m_ActiveQuest.TargetParam);
                break;
            case QuestType.DungeonClear:
                // 던전 클리어도 누적 횟수이므로 진행도 사용
                currentCount = DataManager.Instance.PlayerData.QuestProgress;
                break;
        }

        UpdateProgress(currentCount);
    }

    private void UpdateProgress(int _count)
    {
        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id)) return;

        DataManager.Instance.PlayerData.QuestProgress = _count;
        OnQuestProgressUpdated?.Invoke(m_ActiveQuest, _count);

        if (_count >= m_ActiveQuest.TargetValue)
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        CDLogger.Log($"[Quest] 퀘스트 달성!: {m_ActiveQuest.Id}", CDLogType.Gameplay);
        
        var completedQuest = m_ActiveQuest;
        
        // 1. 완료 목록에 저장
        if (!DataManager.Instance.PlayerData.CompletedQuestIds.Contains(completedQuest.Id))
        {
            DataManager.Instance.PlayerData.CompletedQuestIds.Add(completedQuest.Id);
        }

        // 2. 실제 보상 지급
        foreach (var reward in completedQuest.Rewards)
        {
            if (reward.Key.ToLower() == GlobalData.ID.Gold) DataManager.Instance.PlayerData.AddGold(reward.Value);
            else PlayerInventoryUtil.AddItem(reward.Key, (int)reward.Value);
        }

        DataManager.Instance.SaveData();
        OnQuestCompleted?.Invoke(completedQuest);
        EventBus.Publish(new QuestCompleteEvent { QuestId = completedQuest.Id });

        // [추가] 마을 역사 기록
        VillageHistoryManager.Instance.RecordEvent("VillageHistory_QuestCompleted", completedQuest.Id);

        // [수정] 모든 연출 시퀀스(해금, 다이얼로그, 보상)를 비동기로 통합 제어
        ProcessCompleteSequence(completedQuest).Forget();
    }

    private async UniTaskVoid ProcessCompleteSequence(QuestSettingDataElement _quest)
    {
        // [추가] 한 프레임 대기하여 이벤트를 발생시킨 로직(예: 건축 배치)이 마무리될 시간을 줌
        await UniTask.Yield();

        // 4-1. 기능 해금 체크 및 팝업 (가장 먼저 보여줌)
        await CheckFeatureUnlockAsync(_quest.Id);

        // 4-2. 종료 다이얼로그 재생 (있을 경우)
        if (!string.IsNullOrEmpty(_quest.EndDialogId))
        {
            var tcs = new UniTaskCompletionSource();
            Action onEnd = null;
            onEnd = () => {
                DialogueManager.Instance.OnDialogueEnded -= onEnd;
                tcs.TrySetResult();
            };
            DialogueManager.Instance.OnDialogueEnded += onEnd;
            DialogueManager.Instance.StartDialogue(_quest.EndDialogId);
            
            await tcs.Task;
        }

        // 4-3. 보상 팝업 연출
        if (_quest.Rewards.Count > 0)
        {
            var rewardPopup = UIManager.Instance.ShowPopup<RewardPopup>(CanvasType.System_Overlay);
            if (rewardPopup != null)
            {
                var tcs = new UniTaskCompletionSource();
                await rewardPopup.SetData(_quest.Rewards, () => tcs.TrySetResult());
                await tcs.Task;
            }
        }

        // 4-4. 다음 퀘스트 시작
        StartNextMainQuest();
    }

    private async UniTask CheckFeatureUnlockAsync(string _questId)
    {
        // 시트 데이터(ContentUnlock)에서 현재 퀘스트 ID를 조건으로 가진 모든 해금 항목 찾기
        var unlockData = DataManager.Instance.GameData.ContentUnlockSettingData.ContentUnlockDatas
            .Where(d => d.RequiredQuestId == _questId)
            .ToList();

        if (unlockData.Count == 0) return;

        // [수정] 여러 개의 해금을 하나의 팝업에서 연출
        var popup = UIManager.Instance.ShowPopup<NewContentUnlockPopup>(CanvasType.System_Overlay);
        if (popup != null)
        {
            var tcs = new UniTaskCompletionSource();
            var featureKeys = unlockData.Select(d => d.Id).ToList();

            popup.SetData(featureKeys, () => tcs.TrySetResult());
            CDLogger.Log($"[Quest] 기능 해금 알림: {string.Join(", ", featureKeys)}", CDLogType.Gameplay);

            await tcs.Task; // 유저가 확인 버튼을 누를 때까지 대기
        }
    }
    #region Event Handlers
    private void OnBuildingPlaced(BuildingPlacedEvent _ev)
    {
        if (m_ActiveQuest != null && (m_ActiveQuest.Type == QuestType.Build || m_ActiveQuest.Type == QuestType.Population))
        {
            CheckProgress();
        }
    }

    private void OnHatchCompleted(HatchCompleteEvent _ev)
    {
        if (m_ActiveQuest == null) return;

        // [수정] 부화 완료(Finished) 시점에 횟수 누적, 결과 수령(Claimed) 시점에 인구수 체크
        if (_ev.Type == HatchEventType.Finished)
        {
            if (m_ActiveQuest.Type == QuestType.Hatch)
            {
                UpdateProgress(DataManager.Instance.PlayerData.QuestProgress + 1);
            }
        }
        else if (_ev.Type == HatchEventType.Claimed)
        {
            if (m_ActiveQuest.Type == QuestType.Population)
            {
                CheckProgress();
            }
        }
    }

    private void OnInventoryUpdated(InventoryUpdateEvent _ev)
    {
        if (m_ActiveQuest != null && m_ActiveQuest.Type == QuestType.CollectItem && _ev.UpdatedItemId == m_ActiveQuest.TargetParam)
        {
            CheckProgress();
        }
    }

    private void OnDungeonCleared(DungeonClearEvent _ev)
    {
        if (m_ActiveQuest != null && m_ActiveQuest.Type == QuestType.DungeonClear)
        {
            if (string.IsNullOrEmpty(m_ActiveQuest.TargetParam) || m_ActiveQuest.TargetParam == _ev.DungeonId)
            {
                UpdateProgress(DataManager.Instance.PlayerData.QuestProgress + 1);
            }
        }
    }
    #endregion

    public void OnDestroy()
    {
        EventBus.Unsubscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        EventBus.Unsubscribe<HatchCompleteEvent>(OnHatchCompleted);
        EventBus.Unsubscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        EventBus.Unsubscribe<DungeonClearEvent>(OnDungeonCleared);
    }

    /// <summary>
    /// 현재 진행 중인 퀘스트의 관련 화면으로 이동하거나 가이드를 제공합니다.
    /// </summary>
    public void NavigateToActiveQuest()
    {
        if (m_ActiveQuest == null) return;

        switch (m_ActiveQuest.Type)
        {
            case QuestType.Build:
                UIManager.Instance.ShowPopup<BuildingPopup>(CanvasType.HUD_Overlay);
                break;

            case QuestType.Hatch:
            case QuestType.Population:
                // 부화소가 이미 있는지 확인
                var hatchStation = DataManager.Instance.PlayerData.PlacedBuildings.FirstOrDefault(b => b.BuildingId == GlobalData.ID.HatchStation);
                if (hatchStation != null)
                {
                    // 부화소 팝업 열기
                    UIManager.Instance.ShowPopup<HatchStationPopup>(CanvasType.HUD_Overlay);
                }
                else
                {
                    // 부화소 먼저 지으라고 건축 창 열어줌
                    UIManager.Instance.ShowPopup<BuildingPopup>(CanvasType.HUD_Overlay);
                    UIManager.Instance.ShowToastMessage(LocalizingManager.Instance.GetText(LocalizationCategory.ToastMessage, "NeedBuildHatchStation"));
                }
                break;

            case QuestType.DungeonClear:
                UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
                break;

            case QuestType.CollectItem:
                // 아이템 획득처에 따라 다르지만 기본적으로 던전 목록 열기
                UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
                break;
        }
    }
}
