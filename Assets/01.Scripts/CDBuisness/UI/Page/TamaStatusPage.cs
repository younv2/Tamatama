using CD.Core;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 타마의 모든 상세 정보를 통합해서 보여주는 페이지 (하단 70% 영역)
/// </summary>
public class TamaStatusPage : TabPage
{
    [Header("[Left: Personality - 4 Axes]")]
    [SerializeField] private GaugeUI[] m_PersonalityGauges; // Bipolar 슬라이더 (B|C, E|T, S|I, O|P)
    [SerializeField] private TextUI m_PersonalityName;

    [Header("[Right: Core Stats - Radar Chart]")]
    [SerializeField] private RadarChart m_StatChart; // 6축 (STR, AGI, INT, LUK, VIT, END)
    
    [Header("[Detailed Stats - 2 Column Grid]")]
    [SerializeField] private TextUI m_AtkText;
    [SerializeField] private TextUI m_DefText;
    [SerializeField] private TextUI m_SpeedText;
    [SerializeField] private TextUI m_CritText;

    [Header("[Equipment - 1x4 Row]")]
    [SerializeField] private ItemSlot[] m_EquipSlots; // Head, Body, Weapon, Acc 순서 가정

    [Header("[Economy & Status]")]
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

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        RefreshUI();
    }

    public void RefreshUI()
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
        
        // 4. 장비 슬롯 업데이트 (TODO: 실제 장착 데이터 연동 필요 시 확장)
        
        // 5. 경제 정보
        if (m_GoldText != null) m_GoldText.text = m_Data.Gold.ToString("N0");
        if (m_DebtText != null)
        {
            m_DebtText.text = m_Data.Debt.ToString("N0");
            m_DebtText.gameObject.SetActive(m_Data.Debt > 0);
        }
        if (m_DevianceText != null) m_DevianceText.text = $"{m_Data.GetDevianceProbability():F1}%";

        // 6. 스킬 리스트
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
            labels[i] = $"{mainTypes[i].ToString()[0]}\n{stat.Grade}"; // 공간 절약을 위해 첫 글자만 표시 (S, A, I 등)
        }

        m_StatChart.UpdateElements(stats, labels);
    }
}
