using CD.Core;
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

    private BaseInventoryItemData m_TamaData;

    public override void OnInit()
    {
        SetClickEvent();
    }
    public override void UpdateUI()
    {
        if (m_TamaData == null)
            return;


    }
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_TamaData == null)
            return;

        CDLogger.Log("타마 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_TamaData = null;
        ClearSlot();
    }

    public void SetItem(BaseInventoryItemData _item)
    {
        m_TamaData = _item;
        UpdateUI();
    }

}

