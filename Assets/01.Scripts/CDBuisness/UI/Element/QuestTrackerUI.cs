using CD.Core;
using UnityEngine;
using UnityEngine.UI;

public class QuestTrackerUI : BaseUI
{
    [SerializeField] private TextUI m_QuestTitleText;
    [SerializeField] private TextUI m_ProgressText;

    public override void OnInit()
    {
        QuestManager.Instance.OnQuestActivated += RefreshUI;
        QuestManager.Instance.OnQuestProgressUpdated += (q, p) => RefreshUI(q);
        QuestManager.Instance.OnQuestCompleted += (q) => gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        RefreshUI(QuestManager.Instance.ActiveQuest);
    }

    private void RefreshUI(QuestSettingDataElement _quest)
    {
        if (_quest == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        
        // [수정] 이미 정의된 QuestTitle 카테고리에서 퀘스트 ID로 직접 가져오기
        m_QuestTitleText.text = LocalizingManager.Instance.GetText("QuestTitle", _quest.Id);
        
        int currentProgress = DataManager.Instance.PlayerData.QuestProgress;
        m_ProgressText.text = $"{currentProgress} / {_quest.TargetValue}";
    }

    public override void UpdateUI() { }
}
