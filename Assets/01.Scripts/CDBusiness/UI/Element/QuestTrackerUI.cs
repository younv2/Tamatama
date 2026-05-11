using CD.Core;
using UnityEngine;
using UnityEngine.UI;

public class QuestTrackerUI : BaseUI
{
    [SerializeField] private TextUI m_QuestTitleText;
    [SerializeField] private TextUI m_ProgressText;
    [SerializeField] private CDButton m_ClickArea;

    public override void OnInit()
    {
        if (QuestManager.Instance == null) return;

        QuestManager.Instance.OnQuestActivated += RefreshUI;
        QuestManager.Instance.OnQuestProgressUpdated += (q, p) => RefreshUI(q);
        QuestManager.Instance.OnQuestCompleted += (q) => gameObject.SetActive(false);

        // [추가] 클릭 시 상세 정보 팝업 열기
        m_ClickArea?.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<QuestDetailPopup>(CanvasType.HUD_Overlay);
        });

        // [추가] 초기화 시점에 이미 활성화된 퀘스트가 있다면 즉시 표시
        if (QuestManager.Instance.ActiveQuest != null)
        {
            RefreshUI(QuestManager.Instance.ActiveQuest);
        }
        else
        {
            gameObject.SetActive(false);
        }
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
        m_QuestTitleText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.QuestTitle, _quest.Id));
        
        int currentProgress = DataManager.Instance.PlayerData.QuestProgress;
        m_ProgressText.SetTextOverride($"{currentProgress} / {_quest.TargetValue}");
    }

    public override void UpdateUI() { }
}
