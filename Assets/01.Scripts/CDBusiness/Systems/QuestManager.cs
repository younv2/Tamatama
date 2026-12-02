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

    public bool IsQuestCompleted(string _questId)
    {
        if (string.IsNullOrEmpty(_questId)) return true;

        var playerData = DataManager.Instance.PlayerData;
        if (playerData.CompletedQuestIds.Contains(_questId)) return true;

        if (IsPredecessor(_questId, playerData.ActiveQuestId)) return true;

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

            // [추가] 재시작 시 진행 중인 퀘스트의 가이드 복구
            if (m_ActiveQuest.GuidePath != null && m_ActiveQuest.GuidePath.Count > 0)
            {
                UIGuideManager.Instance.ShowGuide(m_ActiveQuest.GuidePath);
            }

            if (DataManager.Instance.PlayerData.CompletedQuestIds.Contains(questId))
            {
                CDLogger.Log($"[Quest] 활성 퀘스트({questId})가 이미 완료 상태입니다. 다음 퀘스트를 탐색합니다.", CDLogType.System);
                StartNextMainQuest();
            }
        }
    }

    private void SubscribeEvents()
    {
        EventBus.Subscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        EventBus.Subscribe<HatchCompleteEvent>(OnHatchCompleted);
        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        EventBus.Subscribe<DungeonClearEvent>(OnDungeonCleared);
    }

    public void StartNextMainQuest()
    {
        var allQuests = DataManager.Instance.GameData.QuestSettingData.QuestDatas;
        QuestSettingDataElement nextQuest = null;

        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id))
        {
            if (m_ActiveQuest == null)
            {
                nextQuest = allQuests.FirstOrDefault(q => string.IsNullOrEmpty(q.PrevQuestId));
            }
            else
            {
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

        // [추가] 가이드 경로가 있으면 가이드 매니저 호출
        if (_quest.GuidePath != null && _quest.GuidePath.Count > 0)
        {
            UIGuideManager.Instance.ShowGuide(_quest.GuidePath);
        }
        else
        {
            UIGuideManager.Instance.HideGuide();
        }

        if (!string.IsNullOrEmpty(_quest.StartDialogId))
        {
            DialogueManager.Instance.StartDialogue(_quest.StartDialogId);
        }
        
        CheckProgress();
    }

    private void CheckProgress()
    {
        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id)) return;

        CDLogger.Log($"[Quest] Checking progress for {m_ActiveQuest.Id}. Type: {m_ActiveQuest.Type}", CDLogType.Gameplay);
        
        int currentCount = 0;
        switch (m_ActiveQuest.Type)
        {
            case QuestType.Build:
                currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == m_ActiveQuest.TargetParam);
                break;
            case QuestType.Hatch:
                currentCount = DataManager.Instance.PlayerData.QuestProgress;
                break;
            case QuestType.Population:
                currentCount = DataManager.Instance.PlayerData.Characters.Count;
                break;
            case QuestType.CollectItem:
                currentCount = (int)PlayerInventoryUtil.GetItemCount(m_ActiveQuest.TargetParam);
                break;
            case QuestType.DungeonClear:
                currentCount = DataManager.Instance.PlayerData.QuestProgress;
                break;
        }

        UpdateProgress(currentCount);
    }

    private void UpdateProgress(int _count)
    {
        if (m_ActiveQuest == null || IsQuestCompleted(m_ActiveQuest.Id)) return;

        CDLogger.Log($"[Quest] Progress update: {m_ActiveQuest.Id} -> {_count}/{m_ActiveQuest.TargetValue}", CDLogType.Gameplay);
        
        DataManager.Instance.PlayerData.QuestProgress = _count;
        OnQuestProgressUpdated?.Invoke(m_ActiveQuest, _count);

        if (_count >= m_ActiveQuest.TargetValue)
        {
            UIGuideManager.Instance.HideGuide(); // 달성 즉시 가이드 제거
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        CDLogger.Log($"[Quest] 퀘스트 달성!: {m_ActiveQuest.Id}", CDLogType.Gameplay);
        
        var completedQuest = m_ActiveQuest;
        
        if (!DataManager.Instance.PlayerData.CompletedQuestIds.Contains(completedQuest.Id))
        {
            DataManager.Instance.PlayerData.CompletedQuestIds.Add(completedQuest.Id);
        }

        foreach (var reward in completedQuest.Rewards)
        {
            if (reward.Key.ToLower() == GlobalData.ID.Gold) DataManager.Instance.PlayerData.AddGold(reward.Value);
            else PlayerInventoryUtil.AddItem(reward.Key, (int)reward.Value);
        }

        DataManager.Instance.SaveData();
        OnQuestCompleted?.Invoke(completedQuest);
        EventBus.Publish(new QuestCompleteEvent { QuestId = completedQuest.Id });

        VillageHistoryManager.Instance.RecordEvent("VillageHistory_QuestCompleted", completedQuest.Id);

        ProcessCompleteSequence(completedQuest).Forget();
    }

    private async UniTaskVoid ProcessCompleteSequence(QuestSettingDataElement _quest)
    {
        await CheckFeatureUnlockAsync(_quest.Id);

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

        StartNextMainQuest();
    }

    private async UniTask CheckFeatureUnlockAsync(string _questId)
    {
        var unlockData = DataManager.Instance.GameData.ContentUnlockSettingData.ContentUnlockDatas
            .Where(d => d.RequiredQuestId == _questId)
            .ToList();

        if (unlockData.Count == 0) return;

        var popup = UIManager.Instance.ShowPopup<NewContentUnlockPopup>(CanvasType.System_Overlay);
        if (popup != null)
        {
            var tcs = new UniTaskCompletionSource();
            var featureKeys = unlockData.Select(d => d.Id).ToList();

            popup.SetData(featureKeys, () => tcs.TrySetResult());
            CDLogger.Log($"[Quest] 기능 해금 알림: {string.Join(", ", featureKeys)}", CDLogType.Gameplay);

            await tcs.Task;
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
                var hatchStation = DataManager.Instance.PlayerData.PlacedBuildings.FirstOrDefault(b => b.BuildingId == GlobalData.ID.HatchStation);
                if (hatchStation != null)
                {
                    UIManager.Instance.ShowPopup<HatchStationPopup>(CanvasType.HUD_Overlay);
                }
                else
                {
                    UIManager.Instance.ShowPopup<BuildingPopup>(CanvasType.HUD_Overlay);
                    UIManager.Instance.ShowToastMessage(LocalizingManager.Instance.GetText(LocalizationCategory.ToastMessage, "NeedBuildHatchStation"));
                }
                break;

            case QuestType.DungeonClear:
                UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
                break;

            case QuestType.CollectItem:
                UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
                break;
        }
    }
}
