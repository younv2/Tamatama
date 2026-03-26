/*
using CD.Core;
using CD.Core.UGUI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TamaDetailPopup_Legacy : BasePopup
{
    [Header("[Character Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_OverallGradeText; // 醫낇빀 ?깃툒 ?쒖떆??
    [SerializeField] private TextUI m_TCodeText; // T-Code ?쒖떆??(BSHO ??
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_RaceText;
    [SerializeField] private TextUI m_AptitudeText;

    [Header("[Stats]")]
    [SerializeField] private RadarChart m_StatChart;

    [Header("[Skills]")]
    [SerializeField] private SkillSlot m_SkillSlotPrefab;
    [SerializeField] private Transform m_SkillContainer;
    
    private CharacterData m_Data;
    private List<SkillSlot> m_SkillSlots = new();

    public override void OnPopupInit()
    {
    }

    public void SetData(CharacterData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 湲곕낯 ?뺣낫
        m_NameText.text = m_Data.Name;
        m_LevelText.text = $"Lv.{m_Data.Level}";
        m_RaceText.text = m_Data.RaceType.ToString();
        m_AptitudeText.text = $"?곸꽦: {m_Data.Aptitude.ToString()}";

        if (m_OverallGradeText != null)
        {
            m_OverallGradeText.text = m_Data.OverallGrade.ToString();
        }

        // ?깃꺽 肄붾뱶(T-Code) ?쒖떆
        if (m_TCodeText != null)
        {
            m_TCodeText.text = $"[ {m_Data.Tendency.GetPersonalityType().ToString()} ]";
        }
        UpdateStatChart();

        // ?ㅽ궗 ?뺣낫 ?낅뜲?댄듃
        //UpdateSkillUI();
    }
    private void UpdateStatChart()
    {
        m_StatChart.UpdateGridLevels((int)StatGrade.MaxGrade);

        Array statType = Enum.GetValues(typeof(StatType));
        float[] stats = new float[statType.Length];
        string[] statsName = new string[statType.Length];
        int i = 0;
        foreach(StatType type in statType)
        {
            statsName[i] = type.ToString();
            stats[i++] = (int)(m_Data.Stats[type].Grade+1)/ (float)StatGrade.MaxGrade;
        }
        m_StatChart.UpdateElements(stats, statsName);
    }
    private void UpdateSkillUI()
    {
        if (m_SkillSlotPrefab == null || m_SkillContainer == null) return;

        // 湲곗〈 ?щ’ ?④린湲?
        foreach (var slot in m_SkillSlots)
        {
            slot.gameObject.SetActive(false);
        }

        // ?ㅽ궗 由ъ뒪???⑹튂湲?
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

*/
