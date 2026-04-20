using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CD.Core;
using System.Linq;

public class DungeonMiniMap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject m_RoomPrefab;
    [SerializeField] private GameObject m_PathPrefab;
    [SerializeField] private Transform m_MapContent; // 맵이 그려질 컨테이너
    [SerializeField] private float m_Spacing = 100f; // 노드 간 간격

    private DungeonMap m_Map;
    private Dictionary<DungeonRoom, GameObject> m_RoomObjects = new();
    private List<GameObject> m_PathObjects = new();

    public void Init(DungeonMap _map)
    {
        m_Map = _map;
        ClearMap();
        DrawMap();
    }

    private void ClearMap()
    {
        foreach (var obj in m_RoomObjects.Values) Destroy(obj);
        foreach (var obj in m_PathObjects) Destroy(obj);
        m_RoomObjects.Clear();
        m_PathObjects.Clear();
    }

    private void DrawMap()
    {
        if (m_Map == null) return;

        // 1. 방(Node) 생성
        foreach (var room in m_Map.Rooms)
        {
            GameObject roomObj = Instantiate(m_RoomPrefab, m_MapContent);
            RectTransform rect = roomObj.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(room.MapPos.x * m_Spacing, room.MapPos.y * m_Spacing);

            // 방 타입에 따른 아이콘/색상 설정 로직
            UpdateRoomUI(room, roomObj);

            // 클릭 이벤트 연결 (유저 개입)
            Button btn = roomObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => OnRoomClicked(room));
            }

            m_RoomObjects.Add(room, roomObj);
        }

        // 2. 길(Path) 생성
        foreach (var room in m_Map.Rooms)
        {
            foreach (var neighbor in room.Neighbors)
            {
                // 중복 방지 (양방향 연결이므로)
                if (room.MapPos.x < neighbor.MapPos.x || room.MapPos.y < neighbor.MapPos.y)
                {
                    DrawPath(room, neighbor);
                }
            }
        }
    }

    private void DrawPath(DungeonRoom _from, DungeonRoom _to)
    {
        GameObject pathObj = Instantiate(m_PathPrefab, m_MapContent);
        pathObj.transform.SetAsFirstSibling(); // 방 아이콘 아래로 보냄

        RectTransform rect = pathObj.GetComponent<RectTransform>();
        Vector2 posA = new Vector2(_from.MapPos.x * m_Spacing, _from.MapPos.y * m_Spacing);
        Vector2 posB = new Vector2(_to.MapPos.x * m_Spacing, _to.MapPos.y * m_Spacing);

        rect.anchoredPosition = (posA + posB) / 2f;
        
        // 방향 계산 및 회전
        Vector2 dir = posB - posA;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rect.rotation = Quaternion.Euler(0, 0, angle);
        
        // 길이 설정
        rect.sizeDelta = new Vector2(dir.magnitude, 5f);
        m_PathObjects.Add(pathObj);
    }

    public void Refresh()
    {
        foreach (var kvp in m_RoomObjects)
        {
            UpdateRoomUI(kvp.Key, kvp.Value);
        }
    }

    private void UpdateRoomUI(DungeonRoom _room, GameObject _obj)
    {
        Image img = _obj.GetComponent<Image>();
        if (img == null) return;

        // 탐험 여부에 따른 밝기 조절
        Color color = _room.IsExplored ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
        
        // 방 타입별 색상 구분 (예시)
        color = _room.Type switch
        {
            DungeonRoomType.Start => Color.green,
            DungeonRoomType.Boss => Color.red,
            DungeonRoomType.Combat => Color.yellow,
            DungeonRoomType.UnknownEvent => Color.cyan,
            _ => color
        };

        img.color = color;
    }

    private void OnRoomClicked(DungeonRoom _room)
    {
        // 던전 시뮬레이터에 선택 신호 전달
        DungeonManager.Instance.NotifyUserRoomSelection(_room);
        CDLogger.Log($"유저 선택: {_room.MapPos} 노드", CDLogType.UI);
    }
}
