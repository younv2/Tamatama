using System;
using Newtonsoft.Json;

public enum ItemType
{
    None,
    Goods,
    Egg,
    Build
}
public enum ItemGrade { Normal, Rare, Epic, Legend }
[Serializable]
public class BaseInventoryItemData
{
    [JsonProperty("Id")] public string Id;
    [JsonProperty("Count")] public long Count;
}
//알 아이템 데이터
[Serializable]
public class EggInventoryItemData : BaseInventoryItemData
{
    
}
//소모품 아이템 데이터
[Serializable]
public class GoodsInventoryItemData : BaseInventoryItemData
{

}
