using CD.Core;
using CD.Core.UGUI;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TamaSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_TamaIcon;
    [SerializeField] private Image m_TamaEdge;
    [SerializeField] private TextUI m_NameText; 
    [SerializeField] private TextUI m_GradeText; // 종합 등급 표시용

    private CharacterData m_CharacterData;

    public void SetData(CharacterData _data)
    {
        m_CharacterData = _data;
        SetClickEvent();
        Init();
    }

    public override void OnInit()
    {
    }
    public override void UpdateUI()
    {
        if (m_CharacterData == null)
            return;

        if (m_NameText != null)
        {
            m_NameText.text = $"Lv.{m_CharacterData.Level} {m_CharacterData.Name}";
        }

        if (m_GradeText != null)
        {
            m_GradeText.text = m_CharacterData.OverallGrade.ToString();
            // 등급별 색상 지정 (간단 예시)
            m_GradeText.color = GetGradeColor(m_CharacterData.OverallGrade);
        }
        
        // TODO: 종족(RaceId)이나 BodyId에 맞는 아이콘(m_TamaIcon) 로드 로직 추가
    }

    private Color GetGradeColor(StatGrade _grade)
    {
        return _grade switch
        {
            StatGrade.SSS => new Color(1f, 0.8f, 0f), // 금색
            StatGrade.SS => new Color(1f, 0.4f, 0f),  // 주황
            StatGrade.S => new Color(0.8f, 0.2f, 1f), // 보라
            StatGrade.A => new Color(1f, 0.2f, 0.2f), // 빨강
            StatGrade.B => new Color(0.2f, 0.2f, 1f), // 파랑
            _ => Color.white
        };
    }
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_CharacterData == null) return;
        
        var popup = UIManager.Instance.ShowPopup<TamaDetailPopup>(CanvasType.HUD_Overlay);
        if (popup != null)
        {
            popup.SetData(m_CharacterData);
        }
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_CharacterData == null)
            return;

        CDLogger.Log("타마 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_CharacterData = null;
        ClearSlot();
    }
}

