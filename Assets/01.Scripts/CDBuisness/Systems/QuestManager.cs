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

    private void LoadActiveQuest()
    {
        string questId = DataManager.Instance.PlayerData.ActiveQuestId;
        if (string.IsNullOrEmpty(questId)) return;

        if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(questId, out var quest))
        {
            m_ActiveQuest = quest;
        }
    }

    private void SubscribeEvents()
    {
        // 다양한 게임 내 이벤트를 구독하여 퀘스트 진척도 갱신
        EventBus.Subscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        EventBus.Subscribe<HatchCompleteEvent>(OnHatchCompleted);
        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        // 필요에 따라 던전 클리어 등 추가 가능
    }

    public void StartNextMainQuest()
    {
        var allQuests = DataManager.Instance.GameData.QuestSettingData.QuestDatas;
        QuestSettingDataElement nextQuest = null;

        if (m_ActiveQuest == null || DataManager.Instance.PlayerData.CompletedQuestIds.Contains(m_ActiveQuest.Id))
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
        if (m_ActiveQuest == null || DataManager.Instance.PlayerData.CompletedQuestIds.Contains(m_ActiveQuest.Id)) return;

        // 현재 퀘스트 타입에 따라 실시간 진척도 재계산
        int currentCount = 0;
        switch (m_ActiveQuest.Type)
        {
            case QuestType.Build:
                currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == m_ActiveQuest.TargetParam);
                break;
            case QuestType.Hatch:
                // 누적 부화 횟수 등 데이터 필요 (여기서는 일단 0)
                break;
            case QuestType.Population:
                currentCount = DataManager.Instance.PlayerData.Characters.Count;
                break;
            case QuestType.CollectItem:
                currentCount = (int)PlayerInventoryUtil.GetItemCount(m_ActiveQuest.TargetParam);
                break;
        }

        UpdateProgress(currentCount);
    }

    private void UpdateProgress(int _count)
    {
        if (m_ActiveQuest == null || DataManager.Instance.PlayerData.CompletedQuestIds.Contains(m_ActiveQuest.Id)) return;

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
            if (reward.Key.ToLower() == "gold") DataManager.Instance.PlayerData.AddGold(reward.Value);
            else PlayerInventoryUtil.AddItem(reward.Key, reward.Value);
        }

        OnQuestCompleted?.Invoke(completedQuest);

        // 3. 기능 해금 체크
        CheckFeatureUnlock(completedQuest.Id);

        // 4. 연출 시퀀스 시작 (다이얼로그 -> 보상 팝업 -> 다음 퀘스트)
        ProcessCompleteSequence(completedQuest).Forget();
    }

    private async UniTaskVoid ProcessCompleteSequence(QuestSettingDataElement _quest)
    {
        // 4-1. 종료 다이얼로그 재생 (있을 경우)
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
            
            await tcs.Task; // 대화가 끝날 때까지 대기
        }

        // 4-2. 보상 팝업 연출
        if (_quest.Rewards.Count > 0)
        {
            var rewardPopup = UIManager.Instance.ShowPopup<RewardPopup>(CanvasType.System_Overlay);
            if (rewardPopup != null)
            {
                var tcs = new UniTaskCompletionSource();
                await rewardPopup.SetData(_quest.Rewards, () => tcs.TrySetResult());
                await tcs.Task; // 유저가 확인 버튼을 누를 때까지 대기
            }
        }

        // 4-3. 다음 퀘스트 시작
        StartNextMainQuest();
    }

    private void CheckFeatureUnlock(string _questId)
    {
        // 시트 데이터에 'UnlockFeatureKey' 같은 필드를 추가하여 확장 가능
        // 현재는 하드코딩 예시 혹은 팝업 호출 구조만 구현
        string featureKey = "";
        switch (_questId)
        {
            case "Q_MAIN_01": featureKey = "Feature_Hatch"; break;
            case "Q_MAIN_02": featureKey = "Feature_Dungeon"; break;
        }

        if (!string.IsNullOrEmpty(featureKey))
        {
            var popup = UIManager.Instance.ShowPopup<NewContentUnlockPopup>(CanvasType.System_Overlay);
            popup.SetData(featureKey);
        }
    }

    #region Event Handlers
    private void OnBuildingPlaced(BuildingPlacedEvent _ev)
    {
        if (m_ActiveQuest != null && m_ActiveQuest.Type == QuestType.Build && _ev.BuildingId == m_ActiveQuest.TargetParam)
        {
            CheckProgress();
        }
    }

    private void OnHatchCompleted(HatchCompleteEvent _ev)
    {
        if (m_ActiveQuest != null && m_ActiveQuest.Type == QuestType.Hatch)
        {
            CheckProgress();
        }
    }

    private void OnInventoryUpdated(InventoryUpdateEvent _ev)
    {
        if (m_ActiveQuest != null && m_ActiveQuest.Type == QuestType.CollectItem && _ev.UpdatedItemId == m_ActiveQuest.TargetParam)
        {
            CheckProgress();
        }
    }
    #endregion

    public void OnDestroy()
    {
        EventBus.Unsubscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        EventBus.Unsubscribe<HatchCompleteEvent>(OnHatchCompleted);
        EventBus.Unsubscribe<InventoryUpdateEvent>(OnInventoryUpdated);
    }
}
