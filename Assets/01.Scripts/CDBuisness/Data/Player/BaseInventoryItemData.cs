using System;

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
    public string Id;
    public long Count; // long으로 변경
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
