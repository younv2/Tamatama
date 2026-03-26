/*
using CD.Core;
using CD.Core.UGUI;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TamaSlot_Legacy : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_TamaIcon;
    [SerializeField] private Image m_TamaEdge;
    [SerializeField] private TextUI m_NameText; 
    [SerializeField] private TextUI m_GradeText; // 醫낇빀 ?깃툒 ?쒖떆??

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
            // ?깃툒蹂??됱긽 吏??(媛꾨떒 ?덉떆)
            m_GradeText.color = GetGradeColor(m_CharacterData.OverallGrade);
        }
        
        // TODO: 醫낆”(RaceId)?대굹 BodyId??留욌뒗 ?꾩씠肄?m_TamaIcon) 濡쒕뱶 濡쒖쭅 異붽?
    }

    private Color GetGradeColor(StatGrade _grade)
    {
        return _grade switch
        {
            StatGrade.SSS => new Color(1f, 0.8f, 0f), // 湲덉깋
            StatGrade.SS => new Color(1f, 0.4f, 0f),  // 二쇳솴
            StatGrade.S => new Color(0.8f, 0.2f, 1f), // 蹂대씪
            StatGrade.A => new Color(1f, 0.2f, 0.2f), // 鍮④컯
            StatGrade.B => new Color(0.2f, 0.2f, 1f), // ?뚮옉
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

        CDLogger.Log("?留??곸꽭 ?띿꽦 蹂댁뿬二쇨린", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_CharacterData = null;
        ClearSlot();
    }
}


*/
