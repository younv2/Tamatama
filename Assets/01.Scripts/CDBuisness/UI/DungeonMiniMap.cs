using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CD.Core;
using System.Linq;

/// <summary>
/// 던전 맵 데이터를 UI 스크롤뷰 내에 시각화하는 컴포넌트 (CDCore 표준 준수)
/// </summary>
public class DungeonMiniMap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private CDButton m_RoomPrefab; // CDButton으로 교체
    [SerializeField] private Image m_PathPrefab;
    [SerializeField] private Transform m_MapContent; 
    [SerializeField] private float m_Spacing = 150f;

    private DungeonMap m_Map;
    
    // CDCore의 SimpleObjectPool 활용
    private SimpleObjectPool<CDButton> m_RoomPool = new SimpleObjectPool<CDButton>();
    private SimpleObjectPool<Image> m_PathPool = new SimpleObjectPool<Image>();
    
    private Dictionary<DungeonRoom, CDButton> m_RoomObjects = new Dictionary<DungeonRoom, CDButton>();

    // 방 클릭 시 발생할 이벤트 (Popup에서 구독)
    public System.Action<DungeonRoom> OnRoomSelected;

    private void Awake()
    {
        // 오브젝트 풀 초기화
        if (m_RoomPrefab != null) m_RoomPool.Init(m_RoomPrefab, m_MapContent);
        if (m_PathPrefab != null) m_PathPool.Init(m_PathPrefab, m_MapContent);
    }

    public void Init(DungeonMap _map)
    {
        m_Map = _map;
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

        // 1. Content 피벗/앵커 강제 고정 (CD 표준 좌표계)
        RectTransform contentRect = m_MapContent.GetComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.zero;
        contentRect.pivot = Vector2.zero;

        // 2. 맵 범위 계산
        int minX = m_Map.Rooms.Min(r => r.MapPos.x);
        int maxX = m_Map.Rooms.Max(r => r.MapPos.x);
        int minY = m_Map.Rooms.Min(r => r.MapPos.y);
        int maxY = m_Map.Rooms.Max(r => r.MapPos.y);

        // 3. Content 크기 갱신
        float width = (maxX - minX + 2) * m_Spacing;
        float height = (maxY - minY + 2) * m_Spacing;
        contentRect.sizeDelta = new Vector2(width, height);

        // 4. 방(Node) 생성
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

            // [변경] CDButton 전용 콜백 설정 (쿨다운 자동 적용)
            roomBtn.SetOnClickCallback((btn) => OnRoomClicked(room));

            m_RoomObjects.Add(room, roomBtn);
        }

        // 5. 길(Path) 생성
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
        
        // 6. 시작 위치 초기화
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
        if (img == null) return;

        Color color = _room.IsExplored ? Color.white : new Color(0.2f, 0.2f, 0.2f, 1f);
        
        color = _room.Type switch
        {
            DungeonRoomType.Start => Color.green,
            DungeonRoomType.Boss => Color.red,
            DungeonRoomType.Combat => Color.white,
            DungeonRoomType.UnknownEvent => Color.cyan,
            _ => color
        };

        img.color = color;
    }

    private void OnRoomClicked(DungeonRoom _room)
    {
        OnRoomSelected?.Invoke(_room);
    }
}
