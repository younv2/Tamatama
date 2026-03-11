using CD.Core;
using UnityEngine;

public class HatchStationPopup : BasePopup
{
    
    [SerializeField] private HatchNest m_NestPrefab;
    [SerializeField] private Transform m_NestContainer;

    private SimpleObjectPool<HatchNest> m_NestPool = new();

    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;

    private SimpleObjectPool<ItemSlot> m_ItemSlotPool = new();

    public override void OnPopupInit()
    {
        m_NestPool.Init(m_NestPrefab, m_NestContainer);
        m_ItemSlotPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);

        m_ItemSlotPrefab.gameObject.SetActive(false);
    }

    public override void UpdateUI()
    {
        var nest = m_NestPool.Get();

        nest.Show();

        InventoryUtil.GetItemsByType(ItemType.Egg).ForEach(item =>
        {
            var slot = m_ItemSlotPool.Get();
            slot.SetItem(item);
            slot.Show();
        });
    }
    public override void OnClose()
    {
        base.OnClose();
    }

    public override void Hide()
    {
        m_ItemSlotPool.ReleaseAll();
        m_NestPool.ReleaseAll();

        base.Hide();
    }
}
