using CD.Core;
using UnityEngine;

public class TamaStatPage : TabPage
{
    [SerializeField] private RadarChart m_StatChart;

    [Header("[Derived Stats]")]
    [SerializeField] private TextUI m_AtkText;
    [SerializeField] private TextUI m_DefText;
    [SerializeField] private TextUI m_CritText;
    [SerializeField] private TextUI m_SpeedText;
    [SerializeField] private TextUI m_WeightText;
    [SerializeField] private TextUI m_SearchRangeText;
    [SerializeField] private TextUI m_GoldText;

    private TamaData m_Data;

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (m_Data == null || m_StatChart == null) return;

        // 주스탯 6종: STR, AGI, INT, LUK, VIT, END
        StatType[] mainTypes = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        float[] stats = new float[mainTypes.Length];
        string[] labels = new string[mainTypes.Length];
        int maxGradeVal = (int)StatGrade.SSS; 

        for (int i = 0; i < mainTypes.Length; i++)
        {
            var stat = m_Data.GetStat(mainTypes[i]);
            
            // 1. 수치 데이터 (0.0 ~ 1.0 비율)
            stats[i] = (int)(stat.Grade + 1) / (float)(maxGradeVal + 1);

            // 2. 라벨 데이터: "STR\nS (100)" 형태로 RadarChart가 표시하게 함
            labels[i] = $"{mainTypes[i]}\n{stat.Grade} ({stat.MaxValue:F0})";
        }

        // RadarChart 내부에서 이 문자열 배열을 받아 라벨을 갱신함
        m_StatChart.UpdateElements(stats, labels);

        // --- 파생 스탯 업데이트 ---
        if (m_AtkText != null)
            m_AtkText.text = $"{m_Data.GetStat(StatType.ATK_Phys).MaxValue:F0} / {m_Data.GetStat(StatType.ATK_Mag).MaxValue:F0}";

        if (m_DefText != null)
            m_DefText.text = $"{m_Data.GetStat(StatType.DEF_Phys).MaxValue:F0} / {m_Data.GetStat(StatType.DEF_Mag).MaxValue:F0}";

        if (m_CritText != null)
            m_CritText.text = $"{m_Data.GetStat(StatType.Crit_Rate).MaxValue * 100:F1}% / {m_Data.GetStat(StatType.Crit_Dmg).MaxValue:F1}x";

        if (m_SpeedText != null)
            m_SpeedText.text = $"{m_Data.GetStat(StatType.MoveSpeed).MaxValue:F0} / {m_Data.GetStat(StatType.ActionSpeed).MaxValue:F1}";

        if (m_WeightText != null)
            m_WeightText.text = $"{m_Data.GetStat(StatType.WeightCapacity).MaxValue:F0}";

        if (m_SearchRangeText != null)
            m_SearchRangeText.text = $"{m_Data.GetStat(StatType.SearchRange).MaxValue:F1}m";

        if (m_GoldText != null)
            m_GoldText.text = m_Data.Gold.ToString("N0");
    }
}
