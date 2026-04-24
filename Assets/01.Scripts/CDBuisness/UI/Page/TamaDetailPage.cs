using CD.Core;
using UnityEngine;
using System.Collections.Generic;

public class TamaDetailPage : TabPage
{
    [Header("[Tendency]")]
    [SerializeField] private TextUI m_PersonalityName;
    [SerializeField] private TextUI[] m_TendencyValueTexts;
    [SerializeField] private TextUI m_AptitudeText;

    [Header("[Job Info]")]
    [SerializeField] private TextUI m_JobText;
    [SerializeField] private TextUI m_JobLevelText;

    [Header("[Stats]")]
    [SerializeField] private GaugeUI m_EnergyGauge;
    [SerializeField] private GaugeUI m_StressGauge;

    [Header("[Economy]")]
    [SerializeField] private TextUI m_GoldText;
    [SerializeField] private TextUI m_DebtText;
    [SerializeField] private TextUI m_DevianceText;

    [Header("[Skills]")]
    [SerializeField] private SkillSlot m_SkillSlotPrefab;
    [SerializeField] private Transform m_SkillContainer;

    private TamaData m_Data;
    private SimpleObjectPool<SkillSlot> m_SkillPool = new();

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        if (m_SkillSlotPrefab != null && m_SkillContainer != null)
        {
            m_SkillPool.Init(m_SkillSlotPrefab, m_SkillContainer);
            m_SkillSlotPrefab.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // 페이지가 활성화된 상태에서 실시간으로 스탯 바 갱신
        if (gameObject.activeInHierarchy && m_Data != null)
        {
            UpdateLiveStats();
        }
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (m_Data == null) return;

        var pType = m_Data.Tendency.GetPersonalityType();
        if (m_PersonalityName != null)
            m_PersonalityName.text = pType.GetLocalizedName();

        if (m_TendencyValueTexts != null && m_TendencyValueTexts.Length >= 4)
        {
            m_TendencyValueTexts[0].text = m_Data.Tendency.Boldness.ToString("F0");
            m_TendencyValueTexts[1].text = m_Data.Tendency.Efficiency.ToString("F0");
            m_TendencyValueTexts[2].text = m_Data.Tendency.Sociability.ToString("F0");
            m_TendencyValueTexts[3].text = m_Data.Tendency.Mindset.ToString("F0");
        }

        if (m_AptitudeText != null)
            m_AptitudeText.text = m_Data.Aptitude.ToString();

        if (m_JobText != null)
            m_JobText.text = LocalizingManager.Instance.GetText("JobName", m_Data.JobId);

        if (m_JobLevelText != null)
            m_JobLevelText.text = $"Lv.{m_Data.JobLevel}";

        UpdateLiveStats();

        m_SkillPool.ReleaseAll();
        if (m_Data.FixedSkills != null)
        {
            foreach (var skillId in m_Data.FixedSkills)
            {
                var slot = m_SkillPool.Get();
                slot.SetData(skillId);
            }
        }
    }

    private void UpdateLiveStats()
    {
        if (m_Data == null) return;

        if (m_EnergyGauge != null)
            m_EnergyGauge.SetGauge(m_Data.GetStat(StatType.Energy).Ratio);
        
        if (m_StressGauge != null)
            m_StressGauge.SetGauge(m_Data.GetStat(StatType.Stress).Ratio);

        if (m_GoldText != null)
            m_GoldText.text = m_Data.Gold.ToString("N0");

        if (m_DebtText != null)
        {
            m_DebtText.text = m_Data.Debt.ToString("N0");
            m_DebtText.gameObject.SetActive(m_Data.Debt > 0);
        }

        if (m_DevianceText != null)
        {
            float prob = m_Data.GetDevianceProbability();
            string colorTag = prob > 70 ? "<color=red>" : (prob > 40 ? "<color=yellow>" : "<color=white>");
            m_DevianceText.text = $"{colorTag}{prob:F1}%</color>";
        }
    }
}
