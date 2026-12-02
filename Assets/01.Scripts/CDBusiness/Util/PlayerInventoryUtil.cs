using System;
using System.Collections.Generic;
using UnityEngine;
using CD.Core;

public static class PlayerInventoryUtil
{
    #region AddItem (아이템 획득)

    public static long AddItem(BaseInventoryItemData _item, long _count)
    {
        if (_item == null) return 0;
        return AddItem(_item.Id, _count);
    }

    public static long AddItem(string _itemId, long _count)
    {
        if (!ItemMetaDataUtil.IsValidItemId(_itemId))
        {
            CDLogger.LogError($"Invalid Item Id: {_itemId}");
            return _count; // 실패 시 받은 개수 그대로 반환
        }

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;

        if (!playerInventory.TryGetValue(type, out var itemList))
        {
            itemList = new List<BaseInventoryItemData>();
            playerInventory[type] = itemList;
        }

        long maxStack = ItemMetaDataUtil.GetItemMaxStack(_itemId);
        
        // 1. 기존에 빈 공간이 있는 슬롯 찾기
        var existingItem = itemList.Find(x => x.Id == _itemId && x.Count < maxStack);

        if (existingItem != null)
        {
            long spaceLeft = maxStack - existingItem.Count;
            long addAmount = Math.Min(_count, spaceLeft);
            
            existingItem.Count += addAmount;
            long remaining = _count - addAmount;

            EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });

            if (remaining > 0)
            {
                // 남은 수량이 있으면 재귀적으로 다음 슬롯 생성/찾기
                return AddItem(_itemId, remaining);
            }
            return 0;
        }
        // 2. 공간 있는 슬롯이 없으면 새 슬롯 생성
        else
        {
            long addAmount = Math.Min(_count, maxStack);
            long remaining = _count - addAmount;

            BaseInventoryItemData itemToAdd = CreateNewItem(_itemId, type);
            itemToAdd.Count = addAmount;
            itemList.Add(itemToAdd);

            EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });

            if (remaining > 0)
            {
                return AddItem(_itemId, remaining);
            }
            return 0;
        }
    }
    #endregion

    #region UseItem (아이템 사용)

    /// <summary>알 사용 — 서버 StartHatch (인벤 차감은 서버)</summary>
    public static async Cysharp.Threading.Tasks.UniTask<bool> UseEggItemAsync(string _itemId)
    {
        if (!ItemMetaDataUtil.IsValidItemId(_itemId))
        {
            CDLogger.LogError($"Invalid Item Id: {_itemId}");
            return false;
        }

        var itemData = GetItemDataById(_itemId);
        if (itemData == null || itemData.Count <= 0)
        {
            CDLogger.Log("인벤토리에 해당 알이 없습니다.", CDLogType.Gameplay);
            return false;
        }

        bool started = await HatchSystem.Instance.StartHatchAsync(_itemId);
        if (started)
            EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });

        return started;
    }


    public static bool UseItem(BaseInventoryItemData _item, int _count = 1)
    {
        if (_item == null) return false;
        return UseItem(_item.Id, _count);
    }

    public static bool UseItem(string _itemId, int _count = 1)
    {
        if (_count <= 0)
        {
            CDLogger.LogWarning($"아이템 사용 개수는 1개 이상이어야 합니다. 요청 개수: {_count}");
            return false;
        }

        if (!ItemMetaDataUtil.IsValidItemId(_itemId))
        {
            CDLogger.LogError($"존재하지 않는 아이템 ID : {_itemId}");
            return false;
        }

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;

        if (!playerInventory.TryGetValue(type, out var itemList))
        {
            CDLogger.Log("해당 아이템 카테고리가 존재하지 않습니다.", CDLogType.Gameplay);
            return false;
        }

        var existingItem = itemList.Find(x => x.Id == _itemId);

        if (existingItem == null || existingItem.Count < _count)
        {
            CDLogger.Log("인벤토리에 해당 아이템이 없거나 개수가 부족합니다.", CDLogType.Gameplay);
            return false;
        }

        // 알: 서버 StartHatch에서 인벤토리 차감
        if (type == ItemType.Egg)
        {
            return UseEggItemAsync(_itemId).GetAwaiter().GetResult();
        }

        // 1. 아이템 효과 먼저 발동 (성공 시에만 소모 진행)
        if (!ItemEffectHandler.ApplyEffectAsync(_itemId).GetAwaiter().GetResult())
        {
            CDLogger.Log($"아이템 효과 발동 실패: {_itemId}. 아이템을 소모하지 않습니다.", CDLogType.Gameplay);
            return false;
        }

        // 2. 효과 발동 성공 시에만 개수 차감
        existingItem.Count -= _count;
        if (existingItem.Count <= 0)
        {
            itemList.Remove(existingItem);
        }

        EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });

        return true;
    }

    /// <summary>
    /// 아이템 효과 발동 없이 단순히 개수만 차감합니다. (건설 비용 등)
    /// </summary>
    public static bool RemoveItem(string _itemId, long _count)
    {
        if (_count <= 0) return true;

        if (!ItemMetaDataUtil.IsValidItemId(_itemId))
        {
            CDLogger.LogError($"존재하지 않는 아이템 ID : {_itemId}");
            return false;
        }

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;

        if (!playerInventory.TryGetValue(type, out var itemList))
        {
            return false;
        }

        var existingItem = itemList.Find(x => x.Id == _itemId);
        if (existingItem == null || existingItem.Count < _count)
        {
            return false;
        }

        existingItem.Count -= _count;
        if (existingItem.Count <= 0)
        {
            itemList.Remove(existingItem);
        }

        EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });
        return true;
    }
    #endregion

    #region Inventory Queries (인벤토리 조회)

    public static List<BaseInventoryItemData> GetItemsByType(ItemType _type)
    {
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;
        if (playerInventory.TryGetValue(_type, out var itemList))
        {
            return itemList;
        }
        return new List<BaseInventoryItemData>();
    }

    public static long GetItemCount(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return 0;

        var item = GetItemDataById(_itemId);
        return item?.Count ?? 0;
    }

    public static BaseInventoryItemData GetItemDataById(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return null;

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;

        if (playerInventory.TryGetValue(type, out var itemList))
        {
            return itemList.Find(x => x.Id == _itemId);
        }
        return null;
    }
    #endregion


    private static BaseInventoryItemData CreateNewItem(string _itemId, ItemType _type)
    {
        switch (_type)
        {
            case ItemType.Egg:
                return new EggInventoryItemData() { Id = _itemId, Count = 0 };
            case ItemType.Goods:
                return new GoodsInventoryItemData() { Id = _itemId, Count = 0 };
            default:
                return new BaseInventoryItemData() { Id = _itemId, Count = 0 };
        }
    }
}