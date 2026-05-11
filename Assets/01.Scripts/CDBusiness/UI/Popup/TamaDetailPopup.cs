using CD.Core;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

/// <summary>
/// 타마 상세 정보 팝업
/// 상단 30% 고정 헤더(Identity) + 하단 70% 가변 페이지(Status/Manage)
/// </summary>
public class TamaDetailPopup : BasePopup
{
    [Header("[Top Identity - 30% Fixed]")]
    [SerializeField] private TamaSlot m_TamaSlot;      // 캐릭터 포트레이트 (좌측 배치)
    [SerializeField] private TextUI m_NameText;        // 이름 (우측 상단)
    [SerializeField] private Button m_EditNameButton;  // 이름 변경 버튼
    [SerializeField] private TextUI m_JobLevelText;    // 직업 및 레벨 (우측 중단)

    [Header("[Survival Gauges - Fixed]")]
    [SerializeField] private GaugeUI m_HpGauge;        // HP 게이지 (우측 하단)
    [SerializeField] private GaugeUI m_EnergyGauge;    // Energy 게이지
    [SerializeField] private GaugeUI m_StressGauge;    // Stress 게이지

    [Header("[Navigation]")]
    [SerializeField] private TabPageController m_TabController;

    private TamaData m_Data;

    public override void OnPopupInit() 
    {
        m_EditNameButton?.onClick.AddListener(OnEditNameClicked);
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;

        // 1. 고정 헤더 데이터 세팅 (이미 활성화된 상태)
        if (m_TamaSlot != null) m_TamaSlot.SetData(m_Data);
        
        // 2. 먼저 페이지를 강제로 활성화 (오브젝트가 Active 상태여야 내부 UI 컴포넌트가 정상 작동함)
        if (m_TabController != null)
        {
            m_TabController.SetPage(0);
        }

        // 3. 활성화된 후 데이터 주입 (Active 상태이므로 TextUI 등에 즉시 반영됨)
        if (m_TabController != null)
        {
            foreach (var info in m_TabController.TabPageInfos)
            {
                if (info.PageObject == null) continue;

                if (info.PageObject is TamaStatusPage statusPage) statusPage.SetData(m_Data);
                else if (info.PageObject is TamaInventoryPage inventoryPage) inventoryPage.SetData(m_Data);
                else if (info.PageObject is TamaManagePage managePage) managePage.SetData(m_Data);
            }
        }
        
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 이름 및 직업 갱신
        if (m_NameText != null) m_NameText.SetTextOverride(m_Data.Name);
        
        // 2. 소속 정보 (직업/종족)
        string jobName = LocalizingManager.Instance.GetText(LocalizationCategory.JobName, m_Data.JobId);
        string raceName = LocalizingManager.Instance.GetText(LocalizationCategory.RaceName, m_Data.RaceType.ToString());
        
        if (m_JobLevelText != null) 
            m_JobLevelText.SetTextOverride($"Lv.{m_Data.Level} / {jobName} / {raceName}");

        // 생존 게이지 실시간 갱신
        if (m_HpGauge != null) m_HpGauge.SetGauge(m_Data.GetStat(StatType.HP).Ratio);
        if (m_EnergyGauge != null) m_EnergyGauge.SetGauge(m_Data.GetStat(StatType.Energy).Ratio);
        if (m_StressGauge != null) m_StressGauge.SetGauge(m_Data.GetStat(StatType.Stress).Ratio);
        
        // 현재 페이지 리프레시 (BaseUI의 UpdateUI를 공통 호출)
        if (m_TabController != null && m_TabController.CurrentPage != null)
        {
            m_TabController.CurrentPage.UpdateUI();
        }
    }

    private void OnEditNameClicked()
    {
        CDLogger.Log("이름 변경 팝업 시도", CDLogType.UI);
    }
}
