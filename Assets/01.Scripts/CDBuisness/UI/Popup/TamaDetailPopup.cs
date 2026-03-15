// [2026-03-15] AI로 작성됨
using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TamaDetailPopup : BasePopup
{
    [Header("[Character Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_TCodeText; // T-Code 표시용 (BSHO 등)
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_RaceText;
    [SerializeField] private TextUI m_AptitudeText;

    [Header("[Stats]")]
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
    [SerializeField] private Transform m_SkillContainer;
    
    private CharacterData m_Data;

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
        m_RaceText.text = m_Data.RaceId;
        m_AptitudeText.text = $"적성: {m_Data.Aptitude.ToString()}";

        // 성격 코드(T-Code) 표시
        if (m_TCodeText != null)
        {
            m_TCodeText.text = $"[ {m_Data.Tendency.GetPersonalityType().ToString()} ]";
        }

        // 스탯 정보 업데이트
        UpdateStatUI(m_Data.Stats.STR, m_StrGrade, m_StrValue);
        UpdateStatUI(m_Data.Stats.AGI, m_AgiGrade, m_AgiValue);
        UpdateStatUI(m_Data.Stats.INT, m_IntGrade, m_IntValue);
        UpdateStatUI(m_Data.Stats.LUK, m_LukGrade, m_LukValue);
        UpdateStatUI(m_Data.Stats.STA, m_StaGrade, m_StaValue);
        UpdateStatUI(m_Data.Stats.END, m_EndGrade, m_EndValue);
    }

    private void UpdateStatUI(IndividualStat _stat, TextUI _gradeTxt, TextUI _valueTxt)
    {
        if (_stat == null || _gradeTxt == null || _valueTxt == null) return;

        _gradeTxt.text = _stat.Grade;
        _valueTxt.text = _stat.Value.ToString("F1");
    }

    public override void OnClose()
    {
        base.OnClose();
    }
}
