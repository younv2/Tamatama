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

    [Header("[Status Info]")]
    [SerializeField] private TextUI m_DevianceText;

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
        // TabPageController에서 호출하는 기존 호환성 유지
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

        // 1. 성격 스펙트럼 업데이트 (중앙 정렬 게이지)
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

        // 2. 레이더 차트 업데이트
        UpdateRadarChart();

        // 3. 상세 스탯 업데이트
        if (m_AtkText != null) m_AtkText.text = $"{m_Data.GetStat(StatType.ATK_Phys).MaxValue:F0}";
        if (m_DefText != null) m_DefText.text = $"{m_Data.GetStat(StatType.DEF_Phys).MaxValue:F0}";
        if (m_SpeedText != null) m_SpeedText.text = $"{m_Data.GetStat(StatType.MoveSpeed).MaxValue:F1}";
        if (m_CritText != null) m_CritText.text = $"{m_Data.GetStat(StatType.Crit_Rate).MaxValue * 100:F0}%";
        
        // 4. 탈선 확률
        if (m_DevianceText != null) m_DevianceText.text = $"{m_Data.GetDevianceProbability():F1}%";

        // 5. 패시브 스킬 갱신
        UpdateSkills();
    }

    private void UpdateSkills()
    {
        m_SkillPool.ReleaseAll();

        // 모든 패시브 스킬 ID 수집 (종족 -> 랜덤 -> 선택 순)
        List<string> allSkillIds = new List<string>();
        if (m_Data.FixedSkills != null) allSkillIds.AddRange(m_Data.FixedSkills);
        if (m_Data.RandomSkills != null) allSkillIds.AddRange(m_Data.RandomSkills);
        if (m_Data.ElectiveSkills != null) allSkillIds.AddRange(m_Data.ElectiveSkills);

        foreach (var skillId in allSkillIds)
        {
            if (string.IsNullOrEmpty(skillId)) continue;
            
            var slot = m_SkillPool.Get();
            slot.SetData(skillId);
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
