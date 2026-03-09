using CD.Core;
using System;
using System.Collections.Generic;

public class InventoryData
{
    public Dictionary<ItemType, List<BaseInventoryItemData>> ItemDatas { get; private set; } = new();

    public void InitData()
    {
        foreach (ItemType type in Enum.GetValues(typeof(ItemType)))
        {
            ItemDatas[type] = new List<BaseInventoryItemData>();
        }

        CDLogger.Log("인벤토리 초기화 완료", CDLogType.Gameplay);
    }
}