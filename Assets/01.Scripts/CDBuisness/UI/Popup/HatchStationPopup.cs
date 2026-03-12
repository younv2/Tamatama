using CD.Core;
using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

public class HatchStationPopup : BasePopup
{
    
    [SerializeField] private HatchNest m_NestPrefab;
    [SerializeField] private Transform m_NestContainer;

    private SimpleObjectPool<HatchNest> m_NestPool = new();

    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;

    private SimpleObjectPool<ItemSlot> m_ItemSlotPool = new();

    private Dictionary<string, ItemSlot> m_ActiveSlots = new();

    public override void OnPopupInit()
    {
        m_NestPool.Init(m_NestPrefab, m_NestContainer);
        m_ItemSlotPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);

        m_ItemSlotPrefab.gameObject.SetActive(false);
    }
    public override void Show()
    {
        base.Show();

        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
    }

    public override void UpdateUI()
    {
        m_ItemSlotPool.ReleaseAll();
        m_ActiveSlots.Clear();

        var nest = m_NestPool.Get();

        nest.Show();

        PlayerInventoryUtil.GetItemsByType(ItemType.Egg).ForEach(item =>
        {
            var slot = m_ItemSlotPool.Get();
            slot.SetItem(item);
            slot.Show();

            m_ActiveSlots.Add(item.Id, slot);
        });
    }
    

    public override void Hide()
    {
        EventBus.Unsubscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        m_ItemSlotPool.ReleaseAll();
        m_NestPool.ReleaseAll();
        m_ActiveSlots.Clear(); 
        base.Hide();
    }
    public override void OnClose()
    {
        base.OnClose();
    }


    private void OnInventoryUpdated(InventoryUpdateEvent _eventData)
    {
        string targetId = _eventData.UpdatedItemId;

        if (ItemMetaDataUtil.GetItemTypeInId(targetId) != ItemType.Egg)
            return;

        var itemData = PlayerInventoryUtil.GetItemDataById(targetId);

        if (m_ActiveSlots.TryGetValue(targetId, out ItemSlot slot))
        {
            if (itemData == null || itemData.Count <= 0)
            {
                m_ItemSlotPool.Release(slot);
                m_ActiveSlots.Remove(targetId);
            }
            else
            {
                slot.SetItem(itemData);
            }
        }
        else
        {
            if (itemData != null && itemData.Count > 0)
            {
                var newSlot = m_ItemSlotPool.Get();
                newSlot.SetItem(itemData);
                newSlot.Show();
                m_ActiveSlots.Add(targetId, newSlot);
            }
        }
        DataManager.Instance.SaveData();
    }
}
