public enum ItemType
{
    None,
    Goods,
    Egg
}
public enum ItemGrade { Normal, Rare, Epic, Legend }
public class BaseInventoryItemData
{
    public string Id;
    public ItemType Type;
    public int Count;
}
//알 아이템 데이터
public class EggInventoryItemData : BaseInventoryItemData
{
    
}
//소모품 아이템 데이터
public class GoodsInventoryItemData : BaseInventoryItemData
{

}
