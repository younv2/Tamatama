using CD.Core;
using UnityEngine;

public class TamaStatPage : TabPage
{
    [SerializeField] private RadarChart m_StatChart;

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
    }
}
