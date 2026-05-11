using CD.Core;
using System.Collections.Generic;

public static class ContentUnlockUtil
{
    /// <summary>
    /// 특정 콘텐츠가 해금되었는지 확인합니다. (시트 데이터 기반)
    /// </summary>
    public static bool IsUnlocked(string _contentKey, bool _showToast = false)
    {
        // 1. 시트 데이터 로드 여부 확인
        if (DataManager.Instance == null || DataManager.Instance.GameData.ContentUnlockSettingData == null)
            return true;

        // 2. 해당 콘텐츠의 해금 조건(퀘스트 ID) 가져오기
        var unlockData = DataManager.Instance.GameData.ContentUnlockSettingData.ContentUnlockDataDic.GetValueOrDefault(_contentKey);
        
        // 조건이 없거나 비어있으면 상시 해금 상태
        if (unlockData == null || string.IsNullOrEmpty(unlockData.RequiredQuestId))
            return true;

        string requiredQuestId = unlockData.RequiredQuestId;

        // 3. 퀘스트 완료 여부 확인
        bool isCleared = DataManager.Instance.PlayerData.CompletedQuestIds.Contains(requiredQuestId);
        
        if (!isCleared && _showToast)
        {
            // 로컬라이징 키 (예: Unlock_Required_Message) -> "{0} 퀘스트를 완료해야 합니다."
            string questTitle = "해당";
            if (DataManager.Instance.GameData.QuestSettingData.QuestDataDic.TryGetValue(requiredQuestId, out var quest))
            if (quest != null)
            {
                questTitle = $"'{LocalizingManager.Instance.GetText(LocalizationCategory.QuestTitle, quest.Id)}'";
            }

            string msg = string.Format(LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, "Required_Message"), questTitle);
            UIManager.Instance.ShowToastMessage(msg);

        return isCleared;
        }
        return false;
    }
}
