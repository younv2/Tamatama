using CD.Core;
using System;
using System.Collections.Generic;

[Serializable]
public class InventoryData
{
    public Dictionary<ItemType, List<BaseInventoryItemData>> ItemDatas { get; private set; } = new();

    public void SetupData()
    {
        foreach (ItemType type in Enum.GetValues(typeof(ItemType)))
        {
            if (!ItemDatas.ContainsKey(type))
            {
                ItemDatas[type] = new List<BaseInventoryItemData>();
            }
        }

        CDLogger.Log("인벤토리 세팅(마이그레이션) 완료", CDLogType.Gameplay);
    }
}