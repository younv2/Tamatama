using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using CD.Core;
using Cysharp.Threading.Tasks;

public class GridManager : Singleton<GridManager>, IInitializable
{
    private Grid m_MainGrid;
    private Tilemap m_GroundTilemap;
    private Tilemap m_ObstacleTilemap;
    
    private Dictionary<Vector2Int, GridEntity> m_OccupiedCells = new();
    private List<GridEntity> m_PlacedEntities = new();

    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        // 1. Grid 오브젝트 찾기
        var gridObj = GameObject.Find("Grid");
        if (gridObj != null)
        {
            m_MainGrid = gridObj.GetComponent<Grid>();
            
            // 2. 자식 타일맵 찾기 (이름 유연하게 대응)
            foreach (Transform child in gridObj.transform)
            {
                if (child.name.Contains("Ground")) m_GroundTilemap = child.GetComponent<Tilemap>();
                if (child.name.Contains("Obstacle")) m_ObstacleTilemap = child.GetComponent<Tilemap>();
            }
        }

        // [진단 로그]
        if (m_MainGrid == null) CDLogger.LogError("[GridManager] 'Grid' 오브젝트를 찾지 못했습니다.");
        else CDLogger.Log("[GridManager] Grid 연결 성공", CDLogType.System);

        if (m_GroundTilemap == null) CDLogger.LogWarning("[GridManager] Ground 타일맵이 없습니다.");
        else CDLogger.Log($"[GridManager] Ground 타일맵 연결됨: {m_GroundTilemap.name}", CDLogType.System);

        if (m_ObstacleTilemap == null) CDLogger.LogWarning("[GridManager] Obstacle 타일맵이 없습니다.");
        else CDLogger.Log($"[GridManager] Obstacle 타일맵 연결됨: {m_ObstacleTilemap.name}", CDLogType.System);

        // [추가] 저장된 건물 데이터 로드
        await LoadBuildings();

        m_IsInit = true;
    }

    public async UniTask LoadBuildings()
    {
        var playerData = DataManager.Instance?.PlayerData;
        if (playerData == null || playerData.PlacedBuildings.Count == 0) return;

        CDLogger.Log($"[GridManager] {playerData.PlacedBuildings.Count}개의 건물을 로드합니다.", CDLogType.System);

        foreach (var saveInfo in playerData.PlacedBuildings)
        {
            if (DataManager.Instance.GameData.BuildingSettingData.BuildingDataDic.TryGetValue(saveInfo.BuildingId, out var data))
            {
                GameObject go = new GameObject($"Building_{data.Id}");
                var building = go.AddComponent<BuildingObject>();
                building.Init(data);
                
                // 스프라이트 로드 (PlacementManager와 중복되는 로직이지만 일단 직접 구현)
                var sr = go.GetComponent<SpriteRenderer>();
                var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(data.SpritePath);
                if (sprite != null && sr != null) sr.sprite = sprite;

                PlaceEntity(building, saveInfo.Origin, false); // 로드 시에는 저장하지 않음
            }
        }
    }

    public void SaveBuildings()
    {
        var playerData = DataManager.Instance?.PlayerData;
        if (playerData == null) return;

        playerData.PlacedBuildings.Clear();
        foreach (var entity in m_PlacedEntities)
        {
            if (entity is BuildingObject building)
            {
                playerData.PlacedBuildings.Add(new BuildingSaveData
                {
                    BuildingId = building.EntityId,
                    Origin = building.Origin,
                    Level = building.Data?.Level ?? 1
                });
            }
        }
        
        DataManager.Instance.RequestSave(); // 자동 저장 트리거
    }

    public bool IsWalkable(Vector2Int _cellPos)
    {
        if (m_MainGrid == null) return false;

        // 1. [절대 규칙] 장애물 타일맵에 타일이 있으면 무조건 불가
        if (m_ObstacleTilemap != null && m_ObstacleTilemap.HasTile((Vector3Int)_cellPos))
        {
            return false; 
        }

        // 2. [건물 규칙] 설치된 건물이 있고, 못 지나가는 건물이면 불가
        if (m_OccupiedCells.TryGetValue(_cellPos, out var entity))
        {
            if (entity != null && !entity.IsWalkable) return false;
        }

        // 3. [바닥 규칙] 바닥 타일이 아예 없으면 낭떠러지로 간주 (선택적 사용 시)
        // if (m_GroundTilemap != null && !m_GroundTilemap.HasTile((Vector3Int)_cellPos)) return false;

        return true;
    }

    public bool CanPlace(Vector2Int _origin, Vector2Int _size)
    {
        for (int x = _origin.x; x < _origin.x + _size.x; x++)
        {
            for (int y = _origin.y; y < _origin.y + _size.y; y++)
            {
                if (!IsWalkable(new Vector2Int(x, y))) return false;
            }
        }
        return true;
    }

    public bool PlaceEntity(GridEntity _entity, Vector2Int _origin, bool _shouldSave = true)
    {
        if (!CanPlace(_origin, _entity.Size)) return false;
        _entity.OnPlaced(_origin);
        for (int x = _origin.x; x < _origin.x + _entity.Size.x; x++)
        {
            for (int y = _origin.y; y < _origin.y + _entity.Size.y; y++)
                m_OccupiedCells[new Vector2Int(x, y)] = _entity;
        }
        _entity.transform.position = CellToWorld(_origin);
        m_PlacedEntities.Add(_entity);

        if (_shouldSave) SaveBuildings();
        return true;
    }

    public Vector2Int WorldToCell(Vector3 _worldPos) => (Vector2Int)m_MainGrid.WorldToCell(_worldPos);
    public Vector3 CellToWorld(Vector2Int _cellPos) => m_MainGrid.GetCellCenterWorld((Vector3Int)_cellPos);

    public GridEntity GetEntityAt(Vector2Int _cellPos)
    {
        m_OccupiedCells.TryGetValue(_cellPos, out var entity);
        return entity;
    }

    public BuildingObject GetNearestBuilding(Vector3 _currentPos, BuildingInteractionType _type, float _maxDist = 20.0f)
    {
        BuildingObject closest = null;
        float minContext = _maxDist;

        foreach (var entity in m_PlacedEntities)
        {
            if (entity is BuildingObject building && building.Data?.InteractionType == _type)
            {
                float dist = Vector3.Distance(_currentPos, building.transform.position);
                if (dist < minContext)
                {
                    minContext = dist;
                    closest = building;
                }
            }
        }
        return closest;
    }

    /// <summary>
    /// 대상 위치 주변에서 가장 가까운 이동 가능한 셀을 찾습니다.
    /// </summary>
    public Vector2Int GetNearestWalkableCell(Vector2Int _target, int _radius = 2)
    {
        if (IsWalkable(_target)) return _target;

        for (int r = 1; r <= _radius; r++)
        {
            for (int x = -r; x <= r; x++)
            {
                for (int y = -r; y <= r; y++)
                {
                    if (Mathf.Abs(x) != r && Mathf.Abs(y) != r) continue;
                    
                    Vector2Int candidate = _target + new Vector2Int(x, y);
                    if (IsWalkable(candidate)) return candidate;
                }
            }
        }
        return _target; // 못 찾으면 자기 자신 반환 (실패 예고)
    }
}
