using CD.Core;
using UnityEngine;

public class TamaDetailPopup : BasePopup
{
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TabPageController m_TabController;
    [SerializeField] private TamaSlot m_TamaSlot;

    private TamaData m_Data;

    public override void OnPopupInit() { }

    public void SetData(TamaData _data)
    {
        m_Data = _data;

        // TabPageController가 관리하는 모든 페이지를 순회하며 데이터 주입 및 갱신
        if (m_TabController != null)
        {
            foreach (var info in m_TabController.TabPageInfos)
            {
                if (info.PageObject == null) continue;

                // 1. 스탯 페이지
                if (info.PageObject is TamaStatPage statPage) statPage.SetData(m_Data);
                // 2. 상세 정보 페이지
                else if (info.PageObject is TamaDetailPage detailPage) detailPage.SetData(m_Data);
                // 3. 메뉴 페이지
                else if (info.PageObject is TamaMenuPage menuPage) menuPage.SetData(m_Data);
            }
        }
        m_TamaSlot.SetData(m_Data);
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 1. 공통 정보 갱신
        if (m_NameText != null) m_NameText.text = m_Data.Name;
        
        string jobName = LocalizingManager.Instance.GetText("JobName", m_Data.JobId);
        if (m_LevelText != null) m_LevelText.text = $"Lv.{m_Data.Level} {jobName}";
        
        if (m_TabController != null && m_TabController.CurrentPage != null)
        {
            if (m_TabController.CurrentPage is TamaStatPage statPage) statPage.RefreshUI();
            else if (m_TabController.CurrentPage is TamaDetailPage detailPage) detailPage.RefreshUI();
        }
    }

}
