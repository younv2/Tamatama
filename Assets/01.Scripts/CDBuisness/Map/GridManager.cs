using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using CD.Core;
using Cysharp.Threading.Tasks;

/// <summary>
/// 그리드 상태(점유 여부, 좌표 계산 등)를 관리하는 순수 클래스 싱글톤
/// </summary>
public class GridManager : Singleton<GridManager>, IInitializable
{
    private Grid m_MainGrid;
    private Tilemap m_GroundTilemap;
    private Tilemap m_ObstacleTilemap;
    
    // 칸마다 어떤 엔티티가 점유하고 있는지 저장
    private Dictionary<Vector2Int, GridEntity> m_OccupiedCells = new();
    
    // 설치된 모든 엔티티 리스트
    private List<GridEntity> m_PlacedEntities = new();

    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        // 씬에서 "Grid"라는 이름의 오브젝트를 찾음
        var gridObj = GameObject.Find("Grid");
        if (gridObj != null)
        {
            m_MainGrid = gridObj.GetComponent<Grid>();
            
            // 자식 오브젝트들 중에서 타일맵을 찾음 (이름 컨벤션 기반)
            m_GroundTilemap = gridObj.transform.Find("Ground")?.GetComponent<Tilemap>();
            m_ObstacleTilemap = gridObj.transform.Find("Obstacles")?.GetComponent<Tilemap>();
        }

        if (m_MainGrid == null)
        {
            CDLogger.LogError("[GridManager] 씬에 'Grid' 오브젝트가 없거나 Grid 컴포넌트가 없습니다.");
        }

        m_IsInit = true;
        CDLogger.Log("GridManager 초기화 완료", CDLogType.System);
        await UniTask.CompletedTask;
    }

    public bool CanPlace(Vector2Int _origin, Vector2Int _size)
    {
        if (m_MainGrid == null) return false;

        for (int x = _origin.x; x < _origin.x + _size.x; x++)
        {
            for (int y = _origin.y; y < _origin.y + _size.y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);

                // 1. 이미 엔티티가 점유 중인지 체크
                if (m_OccupiedCells.ContainsKey(cell))
                {
                    return false;
                }

                // 2. 지형상 장애물이 있는지 체크
                if (m_ObstacleTilemap != null && m_ObstacleTilemap.HasTile((Vector3Int)cell))
                {
                    return false;
                }

                // 3. 바닥 타일이 깔려 있는지 체크 (옵션: 바닥이 없는 곳에는 설치 불가)
                if (m_GroundTilemap != null && !m_GroundTilemap.HasTile((Vector3Int)cell))
                {
                    return false;
                }
            }
        }
        return true;
    }

    public bool PlaceEntity(GridEntity _entity, Vector2Int _origin)
    {
        if (!CanPlace(_origin, _entity.Size)) return false;

        _entity.OnPlaced(_origin);
        
        for (int x = _origin.x; x < _origin.x + _entity.Size.x; x++)
        {
            for (int y = _origin.y; y < _origin.y + _entity.Size.y; y++)
            {
                m_OccupiedCells[new Vector2Int(x, y)] = _entity;
            }
        }

        _entity.transform.position = m_MainGrid.GetCellCenterWorld((Vector3Int)_origin);
        
        m_PlacedEntities.Add(_entity);
        return true;
    }

    /// <summary>
    /// 특정 칸이 타마가 밟고 지나갈 수 있는 곳인지 체크
    /// </summary>
    public bool IsWalkable(Vector2Int _cellPos)
    {
        if (m_MainGrid == null) return false;

        // 1. 해당 칸에 엔티티가 있다면 그 엔티티의 IsWalkable 속성을 따름
        if (m_OccupiedCells.TryGetValue(_cellPos, out var entity))
        {
            return entity.IsWalkable;
        }

        // 2. 지형 장애물(Obstacles) 타일맵에 타일이 있다면 이동 불가
        if (m_ObstacleTilemap != null && m_ObstacleTilemap.HasTile((Vector3Int)_cellPos))
        {
            return false;
        }

        // 3. 바닥(Ground) 타일맵에 타일이 없다면 낭떠러지/이동 불가로 간주
        if (m_GroundTilemap != null && !m_GroundTilemap.HasTile((Vector3Int)_cellPos))
        {
            return false;
        }

        // 엔티티가 없는 빈 바닥은 기본적으로 이동 가능
        return true;
    }

    public Vector2Int WorldToCell(Vector3 _worldPos) => (Vector2Int)m_MainGrid.WorldToCell(_worldPos);
    public Vector3 CellToWorld(Vector2Int _cellPos) => m_MainGrid.GetCellCenterWorld((Vector3Int)_cellPos);

    public GridEntity GetEntityAt(Vector2Int _cellPos)
    {
        if (m_OccupiedCells.TryGetValue(_cellPos, out var entity))
            return entity;
        return null;
    }
}
