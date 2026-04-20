using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CD.Core;
using System.Linq;

/// <summary>
/// 던전 맵 데이터를 시각화하고 유저 예약을 처리하는 컴포넌트
/// </summary>
public class DungeonMiniMap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private CDButton m_RoomPrefab;
    [SerializeField] private Image m_PathPrefab;
    [SerializeField] private Transform m_MapContent; 
    [SerializeField] private float m_Spacing = 150f;

    private DungeonMap m_Map;
    private SimpleObjectPool<CDButton> m_RoomPool = new SimpleObjectPool<CDButton>();
    private SimpleObjectPool<Image> m_PathPool = new SimpleObjectPool<Image>();
    private Dictionary<DungeonRoom, CDButton> m_RoomObjects = new Dictionary<DungeonRoom, CDButton>();

    // 팝업에서 전달받은 현재 시뮬레이터 참조
    private DungeonSimulator m_CurrentSimulator;

    public void Init(DungeonMap _map, DungeonSimulator _simulator)
    {
        m_Map = _map;
        m_CurrentSimulator = _simulator;
        ClearMap();
        DrawMap();
    }

    private void ClearMap()
    {
        m_RoomPool.ReleaseAll();
        m_PathPool.ReleaseAll();
        m_RoomObjects.Clear();
    }

    private void DrawMap()
    {
        if (m_Map == null || m_Map.Rooms.Count == 0) return;

        RectTransform contentRect = m_MapContent.GetComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.zero;
        contentRect.pivot = Vector2.zero;

        int minX = m_Map.Rooms.Min(r => r.MapPos.x);
        int maxX = m_Map.Rooms.Max(r => r.MapPos.x);
        int minY = m_Map.Rooms.Min(r => r.MapPos.y);
        int maxY = m_Map.Rooms.Max(r => r.MapPos.y);

        float width = (maxX - minX + 2) * m_Spacing;
        float height = (maxY - minY + 2) * m_Spacing;
        contentRect.sizeDelta = new Vector2(width, height);

        foreach (var room in m_Map.Rooms)
        {
            CDButton roomBtn = m_RoomPool.Get();
            RectTransform rect = roomBtn.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            
            float posX = (room.MapPos.x - minX + 1) * m_Spacing;
            float posY = (room.MapPos.y - minY + 1) * m_Spacing;
            rect.anchoredPosition = new Vector2(posX, posY);

            UpdateRoomUI(room, roomBtn.gameObject);

            // [변경] 클릭 시 예약 토글 호출
            roomBtn.SetOnClickCallback((btn) => m_CurrentSimulator?.ToggleReservation(room));

            m_RoomObjects.Add(room, roomBtn);
        }

        foreach (var room in m_Map.Rooms)
        {
            foreach (var neighbor in room.Neighbors)
            {
                if (room.MapPos.x < neighbor.MapPos.x || (room.MapPos.x == neighbor.MapPos.x && room.MapPos.y < neighbor.MapPos.y))
                {
                    DrawPath(room, neighbor, minX, minY);
                }
            }
        }
        
        var scrollRect = GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollRect.horizontalNormalizedPosition = 0f;
            scrollRect.verticalNormalizedPosition = 0.5f;
        }
    }

    private void DrawPath(DungeonRoom _from, DungeonRoom _to, int _minX, int _minY)
    {
        Image pathImg = m_PathPool.Get();
        pathImg.transform.SetAsFirstSibling(); 

        RectTransform rect = pathImg.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        
        Vector2 posA = new Vector2((_from.MapPos.x - _minX + 1) * m_Spacing, (_from.MapPos.y - _minY + 1) * m_Spacing);
        Vector2 posB = new Vector2((_to.MapPos.x - _minX + 1) * m_Spacing, (_to.MapPos.y - _minY + 1) * m_Spacing);

        rect.anchoredPosition = (posA + posB) / 2f;
        Vector2 dir = posB - posA;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rect.rotation = Quaternion.Euler(0, 0, angle);
        rect.sizeDelta = new Vector2(dir.magnitude, 10f);
    }

    public void Refresh()
    {
        foreach (var kvp in m_RoomObjects)
        {
            if (kvp.Value != null) UpdateRoomUI(kvp.Key, kvp.Value.gameObject);
        }
    }

    private void UpdateRoomUI(DungeonRoom _room, GameObject _obj)
    {
        Image img = _obj.GetComponent<Image>();
        if (img == null || m_CurrentSimulator == null) return;

        // [색상 규칙 적용]
        if (m_CurrentSimulator.CurrentRoom == _room)
        {
            img.color = Color.green; // 현재 위치 (초록색)
        }
        else if (m_CurrentSimulator.ReservedPath.Contains(_room))
        {
            img.color = new Color(0.6f, 0.2f, 0.9f); // 예약 (보라색)
        }
        else if (_room.IsExplored)
        {
            img.color = new Color(0.2f, 0.5f, 1f); // 클리어 (파란색)
        }
        else
        {
            // 미탐색 상태는 방 타입에 따라 기본 색상 지정
            img.color = _room.Type switch
            {
                DungeonRoomType.Start => Color.green,
                DungeonRoomType.Boss => Color.red,
                DungeonRoomType.UnknownEvent => Color.cyan,
                _ => new Color(0.2f, 0.2f, 0.2f, 1f)
            };
        }
    }

    private void Awake()
    {
        if (m_RoomPrefab != null) m_RoomPool.Init(m_RoomPrefab, m_MapContent);
        if (m_PathPrefab != null) m_PathPool.Init(m_PathPrefab, m_MapContent);
    }
}
