using System;
using System.Collections.Generic;
using UnityEngine;

public enum DungeonRoomType
{
    Start,      // 시작점
    Combat,     // 일반 전투
    UnknownEvent, // [신규] 미지의 이벤트 (럭키/언럭키 미정)
    Boss        // 최종 보스
}

[Serializable]
public class DungeonRoom
{
    public Vector2Int MapPos;           // 미니맵 상의 격자 좌표
    public DungeonRoomType Type;        // 방 종류
    public List<DungeonRoom> Neighbors = new(); // 연결된 인접 방들
    public bool IsExplored = false;     // 탐험 여부

    public DungeonRoom(Vector2Int _pos, DungeonRoomType _type)
    {
        MapPos = _pos;
        Type = _type;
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
