public struct InventoryUpdateEvent
{
    public string UpdatedItemId;
}

public struct HatchCompleteEvent
{
    public int NestIdx;
    public int EggIdx;
}

public struct SaveEvent { }