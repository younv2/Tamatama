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

        // [핵심 수정] 초기화를 먼저 true로 설정하여 TamaManager의 대기를 해제합니다.
        m_IsInit = true;

        // [추가] 저장된 건물 데이터 로드
        await LoadBuildings();
    }

    public async UniTask LoadBuildings()
    {
        var playerData = DataManager.Instance?.PlayerData;
        if (playerData == null || playerData.PlacedBuildings.Count == 0) return;

        CDLogger.Log($"[GridManager] {playerData.PlacedBuildings.Count}개의 건물을 로드합니다.", CDLogType.System);

        foreach (var saveInfo in playerData.PlacedBuildings)
        {
            var settingData = DataManager.Instance.GameData.BuildingSettingData.GetLevelData(saveInfo.BuildingId, saveInfo.Level);
            if (settingData != null)
            {
                GameObject go = new GameObject($"Building_{settingData.Id}");
                var building = go.AddComponent<BuildingObject>();
                
                // 개별 인스턴스 데이터 생성 및 초기화
                var buildingData = new BuildingData(saveInfo, settingData);
                building.Init(buildingData);
                
                // 스프라이트 로드
                var sr = go.GetComponent<SpriteRenderer>();
                var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(settingData.SpritePath);
                if (sprite != null && sr != null) sr.sprite = sprite;

                PlaceEntity(building, saveInfo.Origin, false); // 로드 시에는 저장하지 않음
            }
        }
    }

    public void SaveBuildings()
    {
        var playerData = DataManager.Instance?.PlayerData;
        if (playerData == null) return;

        // 실제 배치된 엔티티들로부터 세이브 데이터 리스트 재구축 (참조 유지 필요 시 확장 필요)
        // 현재는 단순 ID, 좌표, 레벨만 저장하므로 새로 생성해서 덮어씌움
        playerData.PlacedBuildings.Clear();
        foreach (var entity in m_PlacedEntities)
        {
            if (entity is BuildingObject building)
            {
                playerData.PlacedBuildings.Add(new BuildingSaveData
                {
                    BuildingId = building.EntityId,
                    Origin = building.Origin,
                    Level = building.BuildingData?.Level ?? 1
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
        
        // 1. 점유 영역 설정
        for (int x = _origin.x; x < _origin.x + _entity.Size.x; x++)
        {
            for (int y = _origin.y; y < _origin.y + _entity.Size.y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                m_OccupiedCells[cell] = _entity;
            }
        }

        // 2. [추가] 해당 영역에 있는 타마들 밀어내기
        NudgeTamasInArea(_origin, _entity.Size);

        _entity.transform.position = CellToWorld(_origin);
        m_PlacedEntities.Add(_entity);

        if (_shouldSave)
        {
            if (_entity is BuildingObject building)
            {
                VillageHistoryManager.Instance.RecordEvent("VillageHistory_BuildingPlaced", building.BuildingData.SettingData.Id);
            }
            SaveBuildings();
        }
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
        float minDist = _maxDist;

        foreach (var entity in m_PlacedEntities)
        {
            if (entity is not BuildingObject building) continue;
            if (!IsValidPlacedBuilding(building)) continue;
            if (building.BuildingData.SettingData.InteractionType != _type) continue;
            if (!HasWalkableEntrance(building)) continue;

            float dist = Vector3.Distance(_currentPos, building.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = building;
            }
        }
        return closest;
    }

    public List<BuildingObject> GetPlacedBuildings()
    {
        var result = new List<BuildingObject>();
        foreach (var entity in m_PlacedEntities)
        {
            if (entity is BuildingObject building && IsValidPlacedBuilding(building))
                result.Add(building);
        }
        return result;
    }

    private bool IsValidPlacedBuilding(BuildingObject _building)
    {
        return _building != null && !_building.IsPreview
            && _building.BuildingData != null && _building.BuildingData.SettingData != null;
    }

    private bool HasWalkableEntrance(BuildingObject _building)
    {
        Vector2Int bCell = WorldToCell(_building.transform.position);
        Vector2Int entrance = GetNearestWalkableCell(bCell, 3);
        return entrance != bCell;
    }

    private void NudgeTamasInArea(Vector2Int _origin, Vector2Int _size)
    {
        if (TamaManager.Instance == null) return;

        foreach (var tama in TamaManager.Instance.GetActiveTamas())
        {
            Vector2Int tamaCell = WorldToCell(tama.transform.position);
            if (tamaCell.x >= _origin.x && tamaCell.x < _origin.x + _size.x &&
                tamaCell.y >= _origin.y && tamaCell.y < _origin.y + _size.y)
            {
                // 영역 내에 있으면 가장 가까운 안전한 곳으로 즉시 이동
                Vector2Int safeCell = GetNearestWalkableCell(tamaCell, 10);
                tama.transform.position = CellToWorld(safeCell);
                CDLogger.Log($"[Grid] Nudged '{tama.Data.Name}' to {safeCell} (Building Placed)", CDLogType.Gameplay);
            }
        }
    }

    /// <summary>
    /// 대상 위치 주변에서 가장 가까운 이동 가능한 셀을 찾습니다.
    /// </summary>
    public Vector2Int GetNearestWalkableCell(Vector2Int _target, int _radius = 5)
    {
        // 1. 현재 위치가 괜찮으면 바로 반환
        if (IsWalkable(_target)) return _target;

        // 2. 나선형/확장형 탐색
        for (int r = 1; r <= _radius; r++)
        {
            for (int x = -r; x <= r; x++)
            {
                for (int y = -r; y <= r; y++)
                {
                    // 테두리만 검사
                    if (Mathf.Abs(x) != r && Mathf.Abs(y) != r) continue;
                    
                    Vector2Int candidate = _target + new Vector2Int(x, y);
                    if (IsWalkable(candidate)) 
                    {
                        // [강화] 고립 방지: 선택한 칸 주변에 최소 1칸 이상의 여유가 더 있는지 확인
                        if (HasWalkableNeighbor(candidate))
                            return candidate;
                    }
                }
            }
        }
        
        // 3. 정 안되면 0,0 근처 등 마을 광장 위치(임시) 반환
        return Vector2Int.zero; 
    }

    private bool HasWalkableNeighbor(Vector2Int _cell)
    {
        Vector2Int[] neighbors = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        foreach (var n in neighbors)
        {
            if (IsWalkable(_cell + n)) return true;
        }
        return false;
    }
}
