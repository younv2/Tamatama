using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class DungeonResultPopup : BasePopup
{
    [Header("[Result Info]")]
    [SerializeField] private TextUI m_ResultTitleText;
    [SerializeField] private TextUI m_DungeonNameText;
    [SerializeField] private TextUI m_GoldAmountText;

    [Header("[Loot]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;

    [Header("[Controls]")]
    [SerializeField] private CDButton m_ConfirmBtn;

    private SimpleObjectPool<ItemSlot> m_ItemPool = new();
    private System.Action m_OnClosed;

    public override void OnPopupInit()
    {
        m_ItemPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);
        m_ItemSlotPrefab.gameObject.SetActive(false);

        m_ConfirmBtn?.SetOnClickCallback((_) => OnClose());
    }

    public async UniTask SetData(DungeonSimulator _simulator, System.Action _onClosed)
    {
        m_OnClosed = _onClosed;

        // 1. 타이틀 설정
        if (_simulator.IsSuccess)
        {
            m_ResultTitleText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonResult, "Title_Success"));
        }
        else if (_simulator.IsManualRetreat)
        {
            m_ResultTitleText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonResult, "Title_Retreat"));
        }
        else
        {
            m_ResultTitleText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonResult, "Title_Failure"));
        }

        m_DungeonNameText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonName, _simulator.DungeonData.Id));
        m_GoldAmountText.SetTextOverride(_simulator.EarnedGold.ToString("N0"));

        // 2. 아이템 슬롯 생성
        m_ItemPool.ReleaseAll();
        
        // 중복 아이템 합치기
        var combinedLoot = CombineLoot(_simulator.LootItems);

        foreach (var item in combinedLoot)
        {
            var slot = m_ItemPool.Get();
            slot.SetItem(item);
            slot.Show();
            
            // 연출: 하나씩 나타나게 하고 싶다면 약간의 딜레이
            await UniTask.Delay(100);
        }
    }

    private List<BaseInventoryItemData> CombineLoot(List<BaseInventoryItemData> _items)
    {
        Dictionary<string, BaseInventoryItemData> combined = new();
        foreach (var item in _items)
        {
            if (combined.TryGetValue(item.Id, out var existing))
            {
                existing.Count += item.Count;
            }
            else
            {
                combined[item.Id] = new BaseInventoryItemData { Id = item.Id, Count = item.Count, Grade = item.Grade };
            }
        }
        return new List<BaseInventoryItemData>(combined.Values);
    }

    public override void OnClose()
    {
        base.OnClose();
        m_OnClosed?.Invoke();
    }

    public override void UpdateUI() { }
}
