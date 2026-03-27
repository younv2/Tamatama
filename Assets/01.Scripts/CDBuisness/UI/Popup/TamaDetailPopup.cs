using UnityEngine;
using UnityEngine.UIElements;
using System;
using CD.Core;
using CD.Core.UIToolkit;

public class TamaDetailPopup : BasePopup
{
    private Label m_NameLabel;
    private Label m_PersonalityLabel;
    private StatRadar m_StatRadar;
    private CharacterData m_Data;

    protected override void Awake()
    {
        base.Awake();
        m_NameLabel = m_Root.Q<Label>("label-name");
        m_PersonalityLabel = m_Root.Q<Label>("label-personality");
        m_StatRadar = m_Root.Q<StatRadar>("stat-radar");
    }

    public void SetData(CharacterData _data)
    {
        m_Data = _data;
        
        m_NameLabel.text = $"Lv.{_data.Level} {_data.Name}";
        m_PersonalityLabel.text = _data.Tendency.GetPersonalityType().GetKoreanName();

        // 레이더 차트 업데이트 (0~200 범위를 0~1로 정규화)
        float[] normalizedStats = new float[6];
        normalizedStats[0] = Mathf.Clamp01(_data.Stats[StatType.STR].Value / 200f);
        normalizedStats[1] = Mathf.Clamp01(_data.Stats[StatType.AGI].Value / 200f);
        normalizedStats[2] = Mathf.Clamp01(_data.Stats[StatType.INT].Value / 200f);
        normalizedStats[3] = Mathf.Clamp01(_data.Stats[StatType.LUK].Value / 200f);
        normalizedStats[4] = Mathf.Clamp01(_data.Stats[StatType.STA].Value / 200f);
        normalizedStats[5] = Mathf.Clamp01(_data.Stats[StatType.END].Value / 200f);
        
        if (m_StatRadar != null)
        {
            m_StatRadar.SetStats(normalizedStats);
        }

        // 스탯 바 업데이트
        UpdateStat("stat-str", _data.Stats[StatType.STR]);
        UpdateStat("stat-agi", _data.Stats[StatType.AGI]);
        UpdateStat("stat-int", _data.Stats[StatType.INT]);
        UpdateStat("stat-luk", _data.Stats[StatType.LUK]);
        UpdateStat("stat-sta", _data.Stats[StatType.STA]);
        UpdateStat("stat-end", _data.Stats[StatType.END]);
    }

    private void UpdateStat(string _rowName, Stat _stat)
    {
        var row = m_Root.Q<VisualElement>(_rowName);
        if (row == null) return;

        var fill = row.Q<VisualElement>(null, "stat-bar-fill");
        var label = row.Q<Label>(null, "stat-value");

        if (label != null) label.text = Mathf.RoundToInt(_stat.Value).ToString();
        
        // 게이지 비율 (최댓값 200 가정)
        if (fill != null)
        {
            float ratio = Mathf.Clamp01(_stat.Value / 200f);
            fill.style.width = Length.Percent(ratio * 100f);
        }
    }

    protected override void OnShow() { }
    protected override void OnHide() { }
}
