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
    public float EventChance;       // 각 방의 이벤트 확률 (보물 등)
    public float BranchChance;      // 갈림길 발생 확률
    public int StaminaCost;         // 입장 시 소모 스테미너 (마을 재화 개념)
    public float EnergyCostPerRoom; // [신규] 방당 소모되는 지구력 수치
}
