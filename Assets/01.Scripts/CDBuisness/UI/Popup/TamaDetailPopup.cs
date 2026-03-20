// [2026-03-15] AI로 작성됨
using CD.Core;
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
    [SerializeField] private TextUI m_StrGrade;
    [SerializeField] private TextUI m_StrValue;
    [SerializeField] private TextUI m_AgiGrade;
    [SerializeField] private TextUI m_AgiValue;
    [SerializeField] private TextUI m_IntGrade;
    [SerializeField] private TextUI m_IntValue;
    [SerializeField] private TextUI m_LukGrade;
    [SerializeField] private TextUI m_LukValue;
    [SerializeField] private TextUI m_StaGrade;
    [SerializeField] private TextUI m_StaValue;
    [SerializeField] private TextUI m_EndGrade;
    [SerializeField] private TextUI m_EndValue;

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

        // 기본 정보
        m_NameText.text = m_Data.Name;
        m_LevelText.text = $"Lv.{m_Data.Level}";
        m_RaceText.text = m_Data.RaceType.ToString();
        m_AptitudeText.text = $"적성: {m_Data.Aptitude.ToString()}";

        if (m_OverallGradeText != null)
        {
            m_OverallGradeText.text = m_Data.OverallGrade.ToString();
        }

        // 성격 코드(T-Code) 표시
        if (m_TCodeText != null)
        {
            m_TCodeText.text = $"[ {m_Data.Tendency.GetPersonalityType().ToString()} ]";
        }
        m_StatChart.UpdateGridLevels((int)StatGrade.MaxGrade);
        m_StatChart.UpdateElements(new float[6] { ((int)m_Data.Stats[StatType.STR].Grade+1)/(float)StatGrade.MaxGrade, ((int)m_Data.Stats[StatType.AGI].Grade+1)/(float)StatGrade.MaxGrade, ((int)m_Data.Stats[StatType.INT].Grade+1)/(float)StatGrade.MaxGrade,
            ((int)m_Data.Stats[StatType.LUK].Grade+1)/(float)StatGrade.MaxGrade,((int)m_Data.Stats[StatType.STA].Grade+1)/(float)StatGrade.MaxGrade,((int)m_Data.Stats[StatType.END].Grade+1)/(float)StatGrade.MaxGrade });
       /* // 스탯 정보 업데이트
        UpdateStatUI(m_Data.Stats[StatType.STR], m_StrGrade, m_StrValue);
        UpdateStatUI(m_Data.Stats[StatType.AGI], m_AgiGrade, m_AgiValue);
        UpdateStatUI(m_Data.Stats[StatType.INT], m_IntGrade, m_IntValue);
        UpdateStatUI(m_Data.Stats[StatType.LUK], m_LukGrade, m_LukValue);
        UpdateStatUI(m_Data.Stats[StatType.STA], m_StaGrade, m_StaValue);
        UpdateStatUI(m_Data.Stats[StatType.END], m_EndGrade, m_EndValue);

        // 스킬 정보 업데이트
        UpdateSkillUI();*/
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
