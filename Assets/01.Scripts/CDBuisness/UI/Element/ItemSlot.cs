using CD.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : BaseSlot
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
        {
            ClearSlot();
            return;
        }

        var meta = ItemMetaDataUtil.GetItemMetaData(m_ItemData.Id);
        if (meta != null)
        {
            if (m_ItemIcon != null && !string.IsNullOrEmpty(meta.SpriteName))
            {
                // ResourcesSystem을 통해 아이콘 로드 (Addressables 권장되지만 현재 구조에 따름)
                m_ItemIcon.sprite = ResourcesSystem.Instance.LoadResource<Sprite>(meta.SpriteName);
            }
            
            // 등급별 테두리 설정 (추후 확장 가능)
            // if (m_ItemEdge != null) m_ItemEdge.color = GetColorByGrade(meta.Grade);
        }

        if (m_CountText != null)
        {
            m_CountText.text = m_ItemData.Count > 1 ? m_ItemData.Count.ToString() : string.Empty;
        }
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

        CDLogger.Log("아이템 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_ItemData = null;
        ClearSlot();
    }
}

