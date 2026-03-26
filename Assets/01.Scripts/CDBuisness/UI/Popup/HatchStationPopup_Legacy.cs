/*
using CD.Core;
using CD.Core.UGUI;
using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

public class HatchStationPopup_Legacy : BasePopup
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
        EventBus.Subscribe<HatchCompleteEvent>(OnHatchUpdated);
    }

    public override void UpdateUI()
    {
        m_ItemSlotPool.ReleaseAll();
        m_ActiveSlots.Clear();

        // ?μ? ?곗씠???쒖떆
        m_NestPool.ReleaseAll();
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            var nestUI = m_NestPool.Get();
            nestUI.SetData(i);
            nestUI.Show();
        }

        // 蹂댁쑀 以묒씤 ???꾩씠???쒖떆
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
        EventBus.Unsubscribe<HatchCompleteEvent>(OnHatchUpdated);
        m_ItemSlotPool.ReleaseAll();
        m_NestPool.ReleaseAll();
        m_ActiveSlots.Clear(); 
        base.Hide();
    }

    private void OnHatchUpdated(HatchCompleteEvent _eventData)
    {
        // 遺???곗씠?곌? 諛붾뚯뿀?쇰?濡??꾩껜 UI 媛깆떊 (?먮뒗 ?뱀젙 ?μ?留?媛깆떊 媛??
        UpdateUI();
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
        
        // ?곗씠?곌? 蹂寃쎈릺?덉쑝誘濡??꾩껜 UI(?μ? ?ы븿)瑜??ㅼ떆 洹몃┝
        UpdateUI();
        DataManager.Instance.SaveData();
    }
}

*/
