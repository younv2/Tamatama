using CD.Core;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 인벤토리 목록 페이지 (전체 또는 특정 타입 필터링)
/// </summary>
public class InventoryPage : TabPage
{
    [Header("[Filter Settings]")]
    [SerializeField] private ItemType m_FilterType = ItemType.None; // None일 경우 전체 출력

    [Header("[UI Components]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemContainer;

    private SimpleObjectPool<ItemSlot> m_ItemPool = new();

    public override void OnInit()
    {
        if (m_ItemSlotPrefab != null && m_ItemContainer != null)
        {
            m_ItemPool.Init(m_ItemSlotPrefab, m_ItemContainer);
            m_ItemSlotPrefab.gameObject.SetActive(false);
        }
    }

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        Init();
    }

    public override void UpdateUI()
    {
        RefreshInventoryGrid();
    }

    private void RefreshInventoryGrid()
    {
        m_ItemPool.ReleaseAll();

        var inventoryData = DataManager.Instance.PlayerData.InventoryData.ItemDatas;
        List<BaseInventoryItemData> displayItems = new();

        if (m_FilterType == ItemType.None)
        {
            // 전체 아이템 수집
            foreach (var itemList in inventoryData.Values)
            {
                displayItems.AddRange(itemList);
            }
        }
        else
        {
            // 특정 타입만 수집
            if (inventoryData.TryGetValue(m_FilterType, out var itemList))
            {
                displayItems.AddRange(itemList);
            }
        }

        // 아이템 출력 (ID가 있는 것만)
        foreach (var itemData in displayItems.Where(x => !string.IsNullOrEmpty(x.Id)))
        {
            var slot = m_ItemPool.Get();
            slot.SetItem(itemData);
            slot.UpdateUI();
        }
    }
}
