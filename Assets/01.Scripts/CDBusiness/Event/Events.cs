public struct InventoryUpdateEvent
{
    public string UpdatedItemId;
}

public enum HatchEventType
{
    Finished,   // 부화 완료 (대기 상태 진입)
    Claimed,    // 부화 결과 수령 (마을 합류)
    Canceled    // 부화 취소
}

public struct HatchCompleteEvent
{
    public HatchEventType Type;
    public int NestIdx;
    public int EggIdx;
}

public struct SaveEvent { }

public struct BuildingPlacedEvent
{
    public string BuildingId;
    public UnityEngine.Vector2Int Position;
}

public struct DungeonClearEvent
{
    public string DungeonId;
}

public struct QuestCompleteEvent
{
    public string QuestId;
}

public struct QuestActivatedEvent
{
    public string QuestId;
}