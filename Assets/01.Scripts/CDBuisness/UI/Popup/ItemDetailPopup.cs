using CD.Core;
using UnityEngine;

public class ItemDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;
    [SerializeField] private TextUI m_ItemCount;

    [SerializeField] private CDButton m_UseBtn;

    private BaseInventoryItemData m_ItemData;

    public override void OnPopupInit()
    {
        m_ItemSlot.SetOnClickCallback(null);
        m_ItemSlot.SetOnLongClickCallback(null);
        m_UseBtn.SetOnClickCallback(OnClickUseBtn);
    }

    public void SetItemData(BaseInventoryItemData _itemData)
    {
        m_ItemData = _itemData;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_ItemData == null)
            return;
        m_ItemName.text = LocalizingManager.Instance.GetText("ItemName", m_ItemData.Id);
        m_ItemCount.text = m_ItemData.Count.ToString();
    }
    public void OnClickUseBtn(CDButton _btn)
    {
        PlayerInventoryUtil.UseItem(m_ItemData);

        OnClose();
    }
}
