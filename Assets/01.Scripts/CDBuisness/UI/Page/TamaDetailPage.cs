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
}
