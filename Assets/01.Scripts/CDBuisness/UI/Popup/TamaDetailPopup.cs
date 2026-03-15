// [2026-03-15] AI로 작성됨
using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TamaDetailPopup : BasePopup
{
    [Header("[Character Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_RaceText;
    [SerializeField] private TextUI m_AptitudeText;

    [Header("[Stats]")]
    // 6대 스탯 표시 (각 스탯별로 등급과 수치를 보여주는 UI 세트가 있다고 가정)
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
    // 스킬 아이콘 등을 표시할 때 사용할 프리팹 (추후 구현)
    
    private CharacterData m_Data;

    public override void OnPopupInit()
    {
        // 초기화 로직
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
        m_RaceText.text = m_Data.RaceId; // 로컬라이징 필요 시 나중에 처리
        m_AptitudeText.text = $"적성: {m_Data.Aptitude.ToString()}";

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
        _valueTxt.text = _stat.Value.ToString("F1"); // 소수점 한자리까지

        // 등급에 따라 색상을 입히는 로직을 나중에 추가하면 더 좋습니다. (예: SSS는 빨강 등)
    }

    public override void OnClose()
    {
        base.OnClose();
    }
}
