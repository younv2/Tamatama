using UnityEngine;

/// <summary>
/// 그리드 위에 설치되는 모든 오브젝트(건물, 장식물)의 공통 기반 클래스
/// </summary>
public abstract class GridEntity : MonoBehaviour
{
    [Header("Grid Info")]
    public string EntityId;         // 데이터 시트의 ID (Build_01 등)
    public Vector2Int Origin;      // 좌측 하단 시작 좌표 (Cell Position)
    public Vector2Int Size = Vector2Int.one; // 점유 크기 (Width, Height)

    [Header("Settings")]
    public bool IsWalkable = false; // 타마가 밟고 지나갈 수 있는지
    public bool IsInteractable = true; // 타마가 상호작용 가능한지

    // 설치 완료 시 호출 (필요 시 재정의)
    public virtual void OnPlaced(Vector2Int _origin)
    {
        Origin = _origin;
        // Sorting Order 등을 조절하는 로직 추가 가능
        UpdateSortingOrder();
    }

    protected void UpdateSortingOrder()
    {
        // Y축 위치에 따라 SpriteRenderer의 SortingOrder를 조절 (아래쪽이 위로 오도록)
        var renderer = GetComponentInChildren<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = -Origin.y * 10;
        }
    }

    // 타마가 상호작용을 시작할 때 호출될 가상 메서드
    public virtual void OnInteractionStart(TamaObject _tama) { }
    public virtual void OnInteractionEnd(TamaObject _tama) { }

    public virtual void OnClicked() { }
}
