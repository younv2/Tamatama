using CD.Core;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 타마의 모든 상세 정보를 통합해서 보여주는 페이지 (하단 70% 영역)
/// </summary>
public class TamaStatusPage : TabPage
{
    [Header("[Left: Personality - 4 Axes]")]
    [Tooltip("Order: 0:Boldness, 1:Efficiency, 2:Sociability, 3:Mindset")]
    [SerializeField] private GaugeUI[] m_PersonalityGauges; // Bipolar 슬라이더 (B|C, E|T, S|I, O|P)
    [SerializeField] private TextUI m_PersonalityName;

    [Header("[Right: Core Stats - Radar Chart]")]
    [SerializeField] private RadarChart m_StatChart; // 6축 (STR, AGI, INT, LUK, VIT, END)
    
    [Header("[Detailed Stats - 2 Column Grid]")]
    [SerializeField] private TextUI m_AtkText;
    [SerializeField] private TextUI m_DefText;
    [SerializeField] private TextUI m_SpeedText;
    [SerializeField] private TextUI m_CritText;

    [Header("[Passive Skills - Expandable List]")]
    [SerializeField] private SkillSlot m_SkillSlotPrefab;
    [SerializeField] private Transform m_SkillContainer;

    private TamaData m_Data;
    private SimpleObjectPool<SkillSlot> m_SkillPool = new();

    public override void OnInit()
    {
        if (m_SkillSlotPrefab != null && m_SkillContainer != null)
        {
            m_SkillPool.Init(m_SkillSlotPrefab, m_SkillContainer);
            m_SkillSlotPrefab.gameObject.SetActive(false);
        }
    }

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        Init();
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        var tendency = m_Data.Tendency;
        if (m_PersonalityGauges != null && m_PersonalityGauges.Length >= 4)
        {
            m_PersonalityGauges[0].SetGauge(tendency.Boldness / 100f);
            m_PersonalityGauges[1].SetGauge(tendency.Efficiency / 100f);
            m_PersonalityGauges[2].SetGauge(tendency.Sociability / 100f);
            m_PersonalityGauges[3].SetGauge(tendency.Mindset / 100f);
        }
        
        if (m_PersonalityName != null)
            m_PersonalityName.text = tendency.GetPersonalityType().GetLocalizedName();

        UpdateRadarChart();

        if (m_AtkText != null) m_AtkText.text = $"{m_Data.GetStat(StatType.ATK_Phys).MaxValue:F0}";
        if (m_DefText != null) m_DefText.text = $"{m_Data.GetStat(StatType.DEF_Phys).MaxValue:F0}";
        if (m_SpeedText != null) m_SpeedText.text = $"{m_Data.GetStat(StatType.MoveSpeed).MaxValue:F1}";
        if (m_CritText != null) m_CritText.text = $"{m_Data.GetStat(StatType.Crit_Rate).MaxValue * 100:F0}%";

        UpdateSkills();
    }

    private void UpdateSkills()
    {
        m_SkillPool.ReleaseAll();

        // 4개 고정 리스트 생성 (기획: 종족 1, 랜덤 2, 선택 1)
        List<string> displayIds = new List<string> { null, null, null, null };

        // 1. 종족 고유 (Fixed)
        if (m_Data.FixedSkills != null && m_Data.FixedSkills.Count > 0)
            displayIds[0] = m_Data.FixedSkills[0];

        // 2. 랜덤 스킬 (Random x2)
        if (m_Data.RandomSkills != null)
        {
            if (m_Data.RandomSkills.Count > 0) displayIds[1] = m_Data.RandomSkills[0];
            if (m_Data.RandomSkills.Count > 1) displayIds[2] = m_Data.RandomSkills[1];
        }

        // 3. 추후 선택 (Elective)
        if (m_Data.ElectiveSkills != null && m_Data.ElectiveSkills.Count > 0)
            displayIds[3] = m_Data.ElectiveSkills[0];

        // 무조건 4개의 슬롯 생성
        foreach (var skillId in displayIds)
        {
            var slot = m_SkillPool.Get();
            slot.SetData(skillId); // null이 들어가면 SkillSlot에서 빈 칸으로 처리함
            slot.UpdateUI();
        }
    }

    private void UpdateRadarChart()
    {
        if (m_StatChart == null) return;

        StatType[] mainTypes = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        float[] stats = new float[mainTypes.Length];
        string[] labels = new string[mainTypes.Length];
        int maxGradeVal = (int)StatGrade.SSS; 

        for (int i = 0; i < mainTypes.Length; i++)
        {
            var stat = m_Data.GetStat(mainTypes[i]);
            stats[i] = (int)(stat.Grade + 1) / (float)(maxGradeVal + 1);
            labels[i] = $"{mainTypes[i].ToString()}({stat.Grade})";
        }

        m_StatChart.UpdateElements(stats, labels);
    }
}
