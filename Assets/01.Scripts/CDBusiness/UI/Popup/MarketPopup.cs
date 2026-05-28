using System.Collections.Generic;
using UnityEngine;
using CD.Core;

/// <summary>
/// 마을 시장(마켓) 팝업
/// 영주(유저)가 마켓 메이커로서 보유한 재고와 수수료 설정을 확인합니다.
/// </summary>
public class MarketPopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;
    [SerializeField] private TextUI m_MarketFeeText;
    [SerializeField] private ItemBars m_ItemBars;

    private SimpleObjectPool<ItemSlot> m_ItemPool = new();

    public override void OnPopupInit()
    {
        m_ItemPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);
        m_ItemSlotPrefab.gameObject.SetActive(false);

        if (m_ItemBars != null)
        {
            m_ItemBars.Init();
            m_ItemBars.AddBar(GlobalData.ID.Gold);
        }
    }

    public override void Show()
    {
        base.Show();
        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        UpdateUI();
    }

    public override void Hide()
    {
        EventBus.Unsubscribe<InventoryUpdateEvent>(OnInventoryUpdated);
        m_ItemPool.ReleaseAll();
        base.Hide();
    }

    public override void UpdateUI()
    {
        // 1. 수수료 정보 (GlobalConfig 기반)
        float feePercent = EconomySystem.TransactionFeeRate * 100f;
        m_MarketFeeText.text = $"{feePercent:F0}%";

        // 2. 시장 재고 (유저 인벤토리 중 Currency 제외한 아이템들)
        m_ItemPool.ReleaseAll();
        var allItems = DataManager.Instance.PlayerData.InventoryData.AllItems;
        
        foreach (var item in allItems)
        {
            // 골드/다이아몬드 등 재화는 슬롯에 표시하지 않음
            if (ItemMetaDataUtil.GetItemTypeInId(item.Id) == ItemType.Currency) continue;

            var slot = m_ItemPool.Get();
            slot.SetItem(item);
            slot.Show();
        }
    }

    private void OnInventoryUpdated(InventoryUpdateEvent _ev)
    {
        UpdateUI();
    }
}
