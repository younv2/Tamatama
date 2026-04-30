using CD.Core;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : BaseSlot, IPoolable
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
    }

    public override void OnInit() { }

    public override void UpdateUI()
    {
        if (m_ItemData == null || string.IsNullOrEmpty(m_ItemData.Id))
        {
            ResetVisual();
            return;
        }

        var meta = ItemMetaDataUtil.GetItemMetaData(m_ItemData.Id);
        if (meta != null)
        {
            if (m_ItemIcon != null)
            {
                m_ItemIcon.gameObject.SetActive(true);
                if (!string.IsNullOrEmpty(meta.IconImagePath))
                    LoadIconAsync(meta.IconImagePath).Forget();
            }
        }

        if (m_CountText != null)
        {
            m_CountText.text = m_ItemData.Count > 1 ? m_ItemData.Count.ToString() : string.Empty;
            m_CountText.gameObject.SetActive(m_ItemData.Count > 1);
        }
    }

    private void ResetVisual()
    {
        if (m_ItemIcon != null)
        {
            m_ItemIcon.sprite = null;
            m_ItemIcon.gameObject.SetActive(false);
        }

        if (m_CountText != null)
        {
            m_CountText.text = string.Empty;
            m_CountText.gameObject.SetActive(false);
        }
    }

    private async UniTaskVoid LoadIconAsync(string _path)
    {
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_path);
        if (sprite != null && m_ItemIcon != null)
        {
            m_ItemIcon.sprite = sprite;
        }
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_ItemData == null) return;
        var popup = UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);
        if (popup != null) popup.SetItemData(m_ItemData);
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_ItemData == null) return;
        CDLogger.Log("아이템 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_ItemData = null;
        ResetVisual();
        ClearSlot();
    }
}
