using CD.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TamaSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_ItemIcon;
    [SerializeField] private Image m_ItemEdge;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_GradeText;

    private TamaData m_CharacterData;

    public void SetData(TamaData _data)
    {
        m_CharacterData = _data;
        SetClickEvent();
        Init();
    }

    public override void OnInit() { }

    public override void UpdateUI()
    {
        if (m_CharacterData == null)
        {
            ClearSlot();
            return;
        }

        if (m_NameText != null) m_NameText.text = m_CharacterData.Name;
        if (m_LevelText != null) m_LevelText.text = $"Lv.{m_CharacterData.Level}";
        if (m_GradeText != null) m_GradeText.text = m_CharacterData.OverallGrade.ToString();
        
        // 종족별/등급별 테두리 색상 설정 가능
        // if (m_ItemEdge != null) m_ItemEdge.color = ...;
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_CharacterData == null) return;

        CDLogger.Log($"타마 상세 정보 팝업 열기: {m_CharacterData.Name}", CDLogType.UI);
        var popup = UIManager.Instance.ShowPopup<TamaDetailPopup>(CanvasType.HUD_Overlay);
        if (popup != null) popup.SetData(m_CharacterData);
    }

    public void OnRelease()
    {
        m_CharacterData = null;
        ClearSlot();
    }
}
