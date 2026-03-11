using CD.Core;
using System;
using System.Collections.Generic;

public static class InventoryUtil
{

    public static int AddItemInInventory(string _itemId, int _count)
    {
        if(!IsValidItemId(_itemId))
        {
            CDLogger.LogError($"Invalid Item Id: {_itemId}");
            return 0;
        }
        BaseInventoryItemData newItem = CreateNewItem(_itemId);

        return AddItemInInventory(newItem, _count);
    }

    public static int AddItemInInventory(BaseInventoryItemData _item, int _count)
    {
        if (!IsValidItemId(_item.Id))
        {
            CDLogger.LogError($"Invalid Item Id: {_item.Id}");
            return 0;
        }
        ItemType type = GetItemTypeInId(_item.Id);
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;

        if (!playerInventory.TryGetValue(type, out var itemList))
        {
            itemList = new List<BaseInventoryItemData>();
            playerInventory[type] = itemList;
        }

        int maxStack = GetItemMaxStack(_item.Id);
        var existingItem = itemList.Find(x => x.Id == _item.Id);

        // 이미 같은 아이템이 인벤토리에 있는 경우 (스택 추가)
        if (existingItem != null)
        {
            int total = existingItem.Count + _count;

            if (total > maxStack)
            {
                int overflow = total - maxStack;
                existingItem.Count = maxStack;
                return overflow;
            }
            else
            {
                existingItem.Count = total;
                return 0; 
            }
        }
        // 인벤토리에 처음 들어오는 아이템인 경우 (새 슬롯)
        else
        {
            int addAmount = Math.Min(_count, maxStack);
            int overflow = _count - addAmount;

            BaseInventoryItemData itemToAdd = CreateNewItem(_item.Id);
            itemToAdd.Count = addAmount;

            itemList.Add(itemToAdd);

            return overflow;
        }
    }
    public static List<BaseInventoryItemData> GetItemsByType(ItemType _type)
    {
        var playerInventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;
        if (playerInventory.TryGetValue(_type, out var itemList))
        {
            return itemList;
        }
        return new List<BaseInventoryItemData>();
    }
    private static bool IsValidItemId(string _itemId)
    {
        return DataManager.Instance.GameData.ItemSettingData.ItemDataDic.ContainsKey(_itemId);
    }
    private static BaseInventoryItemData CreateNewItem(string _itemId)
    {

        return new BaseInventoryItemData()
        {
            Id = _itemId,
            Count = 0
        };
    }

    private static int GetItemMaxStack(string _itemId)
    {
        if (DataManager.Instance.GameData.ItemSettingData.ItemDataDic.TryGetValue(_itemId, out var itemData))
        {
            return itemData.MaxStack;
        }

        return 99;
    }

    public static ItemType GetItemTypeInId(string _itemId)
    {
        return (ItemType)Enum.Parse(typeof(ItemType), _itemId.Split('_')[0]);
    }

    public static ItemGrade GetItemGradeInId(string _itemId)
    {
        return (ItemGrade)Enum.Parse(typeof(ItemGrade), _itemId.Split('_')[1]);
    }
}