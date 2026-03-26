/*
using CD.Core;
using CD.Core.UGUI;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot_Legacy : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_ItemIcon;
    [SerializeField] private Image m_ItemEdge;
    [SerializeField] private TextUI m_CountText;

    private BaseInventoryItemData m_ItemData;

    public void SetItem(BaseInventoryItemData _item)
    {
        m_ItemData = _item;
        SetClickEvent();
        Init();
    }

    public override void OnInit()
    {
    }
    public override void UpdateUI()
    {
        if (m_ItemData == null)
            return;

        m_CountText.text = m_ItemData.Count > 1 ? m_ItemData.Count.ToString() : string.Empty;

    }
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        var popup = UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);

        popup.SetItemData(m_ItemData);
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_ItemData == null)
            return;

        CDLogger.Log("?꾩씠???곸꽭 ?띿꽦 蹂댁뿬二쇨린", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_ItemData = null;
        ClearSlot();
    }
}


*/
