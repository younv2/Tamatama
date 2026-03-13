using CD.Core;
using UnityEngine;

public class HatchDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;

    [SerializeField] private CDButton m_HatchingBtn;
    [SerializeField] private CDButton m_InstantBtn;
    [SerializeField] private CDButton m_AdBtn;

    private BaseInventoryItemData m_ItemData;

    public override void OnPopupInit()
    {
        m_ItemSlot.SetOnClickCallback(null);
        m_ItemSlot.SetOnLongClickCallback(null);
        m_HatchingBtn.SetOnClickCallback(OnClickHatchingBtn);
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
        m_ItemName.text = LocalizingManager.Instance.GetText("ItemName", m_ItemData.Id);
    }
    public void OnClickHatchingBtn(CDButton _btn)
    {
        CDLogger.Log("부화시키자!");

        OnClose();
    }
    public void OnClickInstantBtn(CDButton _btn)
    {
        CDLogger.Log("재화 깎고 즉시 부화시키자!");

        OnClose();
    }
    public void OnClickAdBtn(CDButton _btn)
    {
        CDLogger.Log("광고 보여주고 반절 단축시켜주자!(1회만)");

        OnClose();
    }
}
