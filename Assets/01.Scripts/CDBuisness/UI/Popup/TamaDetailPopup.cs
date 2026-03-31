using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TamaDetailPopup : BasePopup
{
    [Header("[Character Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_OverallGradeText; // 종합 등급 표시용
    [SerializeField] private TextUI m_TCodeText; // T-Code 표시용 (BSHO 등)
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_RaceText;
    [SerializeField] private TextUI m_AptitudeText;

    [Header("[Stats]")]
    [SerializeField] private RadarChart m_StatChart;

    [Header("[Skills]")]
    [SerializeField] private SkillSlot m_SkillSlotPrefab;
    [SerializeField] private Transform m_SkillContainer;
    
    private TamaData m_Data;
    private List<SkillSlot> m_SkillSlots = new();

    public override void OnPopupInit()
    {
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 기본 정보
        m_NameText.text = m_Data.Name;
        m_LevelText.text = $"Lv.{m_Data.Level}";
        m_RaceText.text = m_Data.RaceType.ToString();
        m_AptitudeText.text = $"적성: {m_Data.Aptitude.ToString()}";

        if (m_OverallGradeText != null)
        {
            m_OverallGradeText.text = m_Data.OverallGrade.ToString();
        }

        // 성격 코드 및 로컬라이징된 이름 표시
        if (m_TCodeText != null)
        {
            var pType = m_Data.Tendency.GetPersonalityType();
            m_TCodeText.text = $"[ {pType.GetLocalizedName()} ] ({pType.ToString()})";
        }
        UpdateStatChart();

        // 스킬 정보 업데이트
        //UpdateSkillUI();
    }
    private void UpdateStatChart()
    {
        if (m_StatChart == null) return;

        int maxGradeVal = (int)StatGrade.MaxGrade; 
        m_StatChart.UpdateGridLevels(maxGradeVal);

        var statTypes = (StatType[])Enum.GetValues(typeof(StatType));
        float[] stats = new float[statTypes.Length];
        string[] statsName = new string[statTypes.Length];
        
        for (int i = 0; i < statTypes.Length; i++)
        {
            StatType type = statTypes[i];
            statsName[i] = type.ToString();
            
            if (m_Data.Stats != null && m_Data.Stats.AllStats.TryGetValue(type, out var stat))
            {
                stats[i] = (int)(stat.Grade + 1) / (float)(maxGradeVal);
            }
            else
            {
                // 데이터가 없는 경우 최소치 표시
                stats[i] = 0.1f;
                CDLogger.LogWarning($"[TamaDetailPopup] 스탯 데이터 누락: {type}");
            }
        }

        m_StatChart.UpdateElements(stats, statsName);
    }
    private void UpdateSkillUI()
    {
        if (m_SkillSlotPrefab == null || m_SkillContainer == null) return;

        // 기존 슬롯 숨기기
        foreach (var slot in m_SkillSlots)
        {
            slot.gameObject.SetActive(false);
        }

        // 스킬 리스트 합치기
        List<string> allSkills = new();
        allSkills.AddRange(m_Data.FixedSkills);
        allSkills.AddRange(m_Data.RandomSkills);
        allSkills.AddRange(m_Data.ElectiveSkills);

        for (int i = 0; i < allSkills.Count; i++)
        {
            if (i >= m_SkillSlots.Count)
            {
                var newSlot = Instantiate(m_SkillSlotPrefab, m_SkillContainer);
                m_SkillSlots.Add(newSlot);
            }

            m_SkillSlots[i].gameObject.SetActive(true);
            m_SkillSlots[i].SetData(allSkills[i]);
        }
    }

    private void UpdateStatUI(Stat _stat, TextUI _gradeTxt, TextUI _valueTxt)
    {
        if (_stat == null || _gradeTxt == null || _valueTxt == null) return;

        _gradeTxt.text = _stat.Grade.ToString();
        _valueTxt.text = _stat.Value.ToString("F1");
    }

    public override void OnClose()
    {
        base.OnClose();
    }
}
