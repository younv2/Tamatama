using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ItemDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;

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

        m_ItemSlot.SetItem(m_ItemData);
        m_ItemName.text = LocalizingManager.Instance.GetText(LocalizationCategory.ItemName, m_ItemData.Id);
    }
    public void OnClickUseBtn(CDButton _btn)
    {
        OnClickUseBtnAsync().Forget();
    }

    private async UniTaskVoid OnClickUseBtnAsync()
    {
        if (m_ItemData == null) return;

        if (ItemMetaDataUtil.GetItemTypeInId(m_ItemData.Id) == ItemType.Egg)
            await PlayerInventoryUtil.UseEggItemAsync(m_ItemData.Id);
        else
            PlayerInventoryUtil.UseItem(m_ItemData);

        OnClose();
    }
}
