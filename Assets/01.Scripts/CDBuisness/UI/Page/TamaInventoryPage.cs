using CD.Core;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 타마 인벤토리 페이지 (장비, 가방, 경제 정보)
/// </summary>
public class TamaInventoryPage : TabPage
{
    [Header("[Equipment - Top]")]
    [SerializeField] private ItemSlot[] m_EquipSlots; // 0:Head, 1:Body, 2:Weapon, 3:Acc

    [Header("[Inventory Grid - Center]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemContainer;

    [Header("[Economy & Weight - Bottom]")]
    [SerializeField] private TextUI m_GoldText;
    [SerializeField] private TextUI m_DebtText;
    [SerializeField] private GaugeUI m_WeightGauge;
    [SerializeField] private TextUI m_WeightText;

    private TamaData m_Data;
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

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 1. 경제 정보 갱신
        if (m_GoldText != null) m_GoldText.text = m_Data.Gold.ToString("N0");
        if (m_DebtText != null)
        {
            m_DebtText.text = m_Data.Debt.ToString("N0");
            m_DebtText.gameObject.SetActive(m_Data.Debt > 0);
        }

        // 2. 무게 정보 갱신
        float currentWeight = m_Data.CurrentWeight;
        float maxWeight = m_Data.WeightCapacity;
        if (m_WeightGauge != null) m_WeightGauge.SetGauge(currentWeight / maxWeight);
        if (m_WeightText != null) m_WeightText.text = $"{currentWeight:F1} / {maxWeight:F0} kg";

        // 3. 장비 슬롯 갱신
        RefreshEquipSlots();

        // 4. 인벤토리 그리드 갱신
        RefreshInventoryGrid();
    }

    private void RefreshEquipSlots()
    {
        if (m_EquipSlots == null || m_EquipSlots.Length < 4) return;

        // Enum 순서에 맞춰 슬롯 셋팅 (Head:1, BodyArmor:2, Weapon:3, Accessory:4)
        SetEquipSlot(EquipmentType.Head, m_EquipSlots[0]);
        SetEquipSlot(EquipmentType.BodyArmor, m_EquipSlots[1]);
        SetEquipSlot(EquipmentType.Weapon, m_EquipSlots[2]);
        SetEquipSlot(EquipmentType.Accessory, m_EquipSlots[3]);
    }

    private void SetEquipSlot(EquipmentType _type, ItemSlot _slot)
    {
        if (_slot == null) return;

        if (m_Data.EquippedItems.TryGetValue(_type, out var itemData))
        {
            _slot.SetItem(itemData);
            _slot.UpdateUI();
        }
        else
        {
            _slot.SetItem(null);
            _slot.UpdateUI();
        }
    }

    private void RefreshInventoryGrid()
    {
        m_ItemPool.ReleaseAll();

        if (m_Data.Inventory == null) return;

        foreach (var itemData in m_Data.Inventory)
        {
            var slot = m_ItemPool.Get();
            slot.SetItem(itemData);
            slot.UpdateUI();
        }
    }
}
