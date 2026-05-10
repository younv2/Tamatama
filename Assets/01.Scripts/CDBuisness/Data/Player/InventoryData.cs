using CD.Core;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class InventoryData
{
    [JsonProperty("ItemDatas")] public Dictionary<ItemType, List<BaseInventoryItemData>> ItemDatas { get; private set; } = new();

    [JsonIgnore]
    public List<BaseInventoryItemData> AllItems
    {
        get
        {
            var list = new List<BaseInventoryItemData>();
            foreach (var items in ItemDatas.Values) list.AddRange(items);
            return list;
        }
    }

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