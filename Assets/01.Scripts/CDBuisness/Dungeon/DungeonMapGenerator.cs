using System.Collections.Generic;
using UnityEngine;

public static class DungeonMapGenerator
{
    /// <summary>
    /// 설정 데이터를 기반으로 던전 지도를 생성합니다.
    /// </summary>
    public static DungeonMap Generate(DungeonSettingDataElement _data)
    {
        DungeonMap map = new DungeonMap();
        Dictionary<Vector2Int, DungeonRoom> roomDic = new Dictionary<Vector2Int, DungeonRoom>();

        // 1. 시작 방 생성 (0, 0)
        Vector2Int currentPos = Vector2Int.zero;
        map.StartRoom = new DungeonRoom(currentPos, DungeonRoomType.Start);
        map.AddRoom(map.StartRoom);
        roomDic.Add(currentPos, map.StartRoom);

        DungeonRoom lastRoom = map.StartRoom;

        // 2. 메인 경로 생성 (RoomCount의 약 70%를 메인 경로로 사용)
        int mainPathCount = Mathf.RoundToInt(_data.RoomCount * 0.7f);
        for (int i = 0; i < mainPathCount; i++)
        {
            currentPos += Vector2Int.right; // 오른쪽으로 전진
            DungeonRoom nextRoom = CreateRoom(currentPos, _data, roomDic, map);
            lastRoom.AddNeighbor(nextRoom);
            lastRoom = nextRoom;
        }

        // 마지막 메인 경로 방을 일단 보스 방으로 설정
        lastRoom.Type = DungeonRoomType.Boss;
        map.BossRoom = lastRoom;

        // 3. 가지치기 (Branching)
        // 나머지 방 개수만큼 기존 방들에서 옆길을 생성
        int remainingRooms = _data.RoomCount - map.Rooms.Count;
        int safetyNet = 0;

        while (remainingRooms > 0 && safetyNet < 100)
        {
            safetyNet++;
            // 기존 방 중 랜덤하게 하나 선택
            DungeonRoom parentRoom = map.Rooms[Random.Range(0, map.Rooms.Count)];
            if (parentRoom.Type == DungeonRoomType.Boss) continue;

            // 상/하 방향 중 하나 선택
            Vector2Int branchDir = Random.value > 0.5f ? Vector2Int.up : Vector2Int.down;
            Vector2Int branchPos = parentRoom.MapPos + branchDir;

            // 이미 방이 있는 위치면 패스
            if (roomDic.ContainsKey(branchPos)) continue;

            DungeonRoom branchRoom = CreateRoom(branchPos, _data, roomDic, map);
            parentRoom.AddNeighbor(branchRoom);
            remainingRooms--;
        }

        return map;
    }

    private static DungeonRoom CreateRoom(Vector2Int _pos, DungeonSettingDataElement _data, Dictionary<Vector2Int, DungeonRoom> _dic, DungeonMap _map)
    {
        // MapTypeChance 기반으로 방 타입 결정
        DungeonRoomType type = DungeonRoomType.Combat;
        string rewardId = "";

        if (_data.MapTypeChance != null && _data.MapTypeChance.Count > 0)
        {
            type = GetRandomRoomType(_data.MapTypeChance);
        }

        // 채집 방일 경우 보상 아이템 결정 (목록 중 하나 랜덤 선택)
        if (type == DungeonRoomType.Gathering && _data.GatheringLootItem != null && _data.GatheringLootItem.Count > 0)
        {
            var keys = new List<string>(_data.GatheringLootItem.Keys);
            rewardId = keys[Random.Range(0, keys.Count)];
        }

        DungeonRoom room = new DungeonRoom(_pos, type, rewardId);
        _map.AddRoom(room);
        _dic.Add(_pos, room);
        return room;
    }

    private static DungeonRoomType GetRandomRoomType(Dictionary<DungeonRoomType, float> _chances)
    {
        float total = 0;
        foreach (var v in _chances.Values) total += v;
        
        float rand = Random.Range(0, total);
        float current = 0;
        foreach (var kvp in _chances)
        {
            current += kvp.Value;
            if (rand <= current) return kvp.Key;
        }
        return DungeonRoomType.Combat;
    }
}
