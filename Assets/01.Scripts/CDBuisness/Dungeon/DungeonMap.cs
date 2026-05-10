using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DungeonRoom
{
    public Vector2Int MapPos;           // 미니맵 상의 격자 좌표
    public DungeonRoomType Type;        // 방 종류
    public string RewardItemId;         // [추가] 채집/이벤트 전용 보상 아이템 ID
    public List<DungeonRoom> Neighbors = new(); // 연결된 인접 방들
    public bool IsExplored = false;     // 탐험 여부

    public DungeonRoom(Vector2Int _pos, DungeonRoomType _type, string _rewardId = "")
    {
        MapPos = _pos;
        Type = _type;
        RewardItemId = _rewardId;
    }

    public void AddNeighbor(DungeonRoom _neighbor)
    {
        if (!Neighbors.Contains(_neighbor))
        {
            Neighbors.Add(_neighbor);
            _neighbor.Neighbors.Add(this); // 양방향 연결
        }
    }
}

public class DungeonMap
{
    public List<DungeonRoom> Rooms = new();
    public DungeonRoom StartRoom;
    public DungeonRoom BossRoom;

    public void AddRoom(DungeonRoom _room)
    {
        Rooms.Add(_room);
    }
}
