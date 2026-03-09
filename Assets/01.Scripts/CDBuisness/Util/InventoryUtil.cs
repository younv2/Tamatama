using System;

public static class InventoryUtil
{
    public static int AddItemInInventory(BaseInventoryItemData _item, int _count)
    {
        ItemType type = GetItemTypeInId(_item.Id);
        var itemList = DataManager.Instance.PlayerData.InventoryData.ItemDatas[type];

        int maxStack = GetItemMaxStack(_item.Id);

        var existingItem = itemList.Find(x => x.Id == _item.Id);

        if (existingItem != null)
        {
            int total = existingItem.Count + _count;

            if (total > maxStack)
            {
                // 최대치까지만 채우고, 초과된 개수(Overflow)를 계산
                int overflow = total - maxStack;
                existingItem.Count = maxStack;

                // 초과분을 반환해서 호출한 쪽에서 처리하게 함 (예: 우편함으로 보내기)
                return overflow;
            }
            else
            {
                existingItem.Count = total;
                return 0; // 넘친 개수 없음
            }
        }
        else
        {
            // 아예 처음 얻는 아이템일 때도 한 번에 맥스치를 넘게 얻을 수 있으므로 방어
            int addAmount = Math.Min(_count, maxStack);
            int overflow = _count - addAmount;

            _item.Count = addAmount;
            itemList.Add(_item);

            return overflow;
        }
    }

    private static int GetItemMaxStack(string _itemId)
    {
        return DataManager.Instance.GameData.ItemSettingData.ItemDataDic[_itemId].MaxStack;
    }

    public static ItemType GetItemTypeInId(string _itemId)
    {
        return (ItemType)Enum.Parse(typeof(ItemType),_itemId.Split('_')[0]);
    }
}

