using System;
using System.Collections.Generic;

[Serializable]
public class DungeonSettingData
{
    public List<DungeonSettingDataElement> DungeonDatas = new();
    public Dictionary<string, DungeonSettingDataElement> DungeonDataDic = new();
}

[Serializable]
public class DungeonSettingDataElement
{
    public string Id;               // 던전 식별자 (dun_forest_01 등)
    public int RoomCount;           // 전체 방 개수
    public float BranchChance;      // 갈림길 발생 확률
    public int StaminaCost;         // 입장 시 소모 스테미너
    public float EnergyCostPerRoom; // 방당 소모되는 지구력 수치

    public Dictionary<string, long> NormalLootItem = new(); // 일반 전투 보상 (ID:개수)

    public Dictionary<string, long> BossLootItem = new();   // 보스전 보상

    public Dictionary<string, long> EventLootItem = new();  // 이벤트 보상

    public Dictionary<string, long> GatheringLootItem = new(); // 채집 보상 (ID:개수)

    public Dictionary<DungeonRoomType, float> MapTypeChance = new(); // 타입별 생성 확률 (Combat:0.5 등)
}
