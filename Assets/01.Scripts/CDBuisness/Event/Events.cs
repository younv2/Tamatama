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

public struct BuildingPlacedEvent
{
    public string BuildingId;
    public UnityEngine.Vector2Int Position;
}