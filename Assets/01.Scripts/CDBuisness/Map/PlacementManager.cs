using UnityEngine;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

/// <summary>
/// 건물을 그리드에 배치하는 논리 로직을 담당하는 순수 클래스 싱글톤
/// </summary>
public class PlacementManager : Singleton<PlacementManager>
{
    private BuildingObject m_CurrentPreview;
    private bool m_IsPlacementMode = false;

    /// <summary>
    /// 외부에서 호출하여 배치 모드 시작
    /// </summary>
    public void StartPlacement(string _buildingId, Vector2Int _size)
    {
        // 1. 기존 프리뷰 제거
        if (m_CurrentPreview != null) Object.Destroy(m_CurrentPreview.gameObject);

        // 2. 새로운 건물 프리뷰 생성
        GameObject go = new GameObject($"Preview_{_buildingId}");
        m_CurrentPreview = go.AddComponent<BuildingObject>();
        m_CurrentPreview.EntityId = _buildingId;
        m_CurrentPreview.Size = _size;
        
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = CreatePlaceholderSprite();
        go.transform.localScale = new Vector3(_size.x, _size.y, 1f); 

        m_IsPlacementMode = true;
        
        // 터치 매니저 모드 변경
        TouchManager.Instance.SetInputMode(GameInputMode.Placement);

        // UI 처리: GNB 숨기고 PlacementUI 표시
        CD.Core.UIToolkit.UIManager.Instance.HideUI<GlobalNavigationBar>();
        CD.Core.UIToolkit.UIManager.Instance.ShowUIAsync<PlacementUI>(CanvasType.HUD).Forget();
        
        CDLogger.Log($"배치 모드 시작: {_buildingId}", CDLogType.Gameplay);
    }

    /// <summary>
    /// TouchManager에 의해 매 프레임 호출됨
    /// </summary>
    public void OnUpdatePlacement(Vector3 _worldPos)
    {
        if (!m_IsPlacementMode || m_CurrentPreview == null) return;

        Vector2Int cellPos = GridManager.Instance.WorldToCell(_worldPos);
        
        // 프리뷰 위치 갱신 (그리드 스냅)
        m_CurrentPreview.transform.position = GridManager.Instance.CellToWorld(cellPos);
        
        // 설치 가능 여부 체크
        bool canPlace = GridManager.Instance.CanPlace(cellPos, m_CurrentPreview.Size);
        m_CurrentPreview.SetPreviewMode(!canPlace);

        // PlacementUI의 확인 버튼 활성화 여부 갱신
        var ui = CD.Core.UIToolkit.UIManager.Instance.GetUI<PlacementUI>();
        if (ui != null)
        {
            ui.SetConfirmButtonInteractable(canPlace);
        }
    }

    /// <summary>
    /// TouchManager 또는 PlacementUI에 의해 호출됨
    /// </summary>
    public void OnConfirmPlacement()
    {
        if (!m_IsPlacementMode || m_CurrentPreview == null) return;

        Vector2Int cellPos = GridManager.Instance.WorldToCell(m_CurrentPreview.transform.position);

        if (GridManager.Instance.CanPlace(cellPos, m_CurrentPreview.Size))
        {
            if (GridManager.Instance.PlaceEntity(m_CurrentPreview, cellPos))
            {
                CDLogger.Log($"건물 배치 성공: {cellPos}", CDLogType.Gameplay);
                EndPlacement();
            }
        }
        else
        {
            CDLogger.LogWarning("해당 위치에는 건물을 설치할 수 없습니다.");
        }
    }

    public void CancelPlacement()
    {
        if (m_CurrentPreview != null) Object.Destroy(m_CurrentPreview.gameObject);
        EndPlacement();
        CDLogger.Log("배치 모드 취소", CDLogType.Gameplay);
    }

    private void EndPlacement()
    {
        m_IsPlacementMode = false;
        m_CurrentPreview = null;

        // 터치 매니저 모드 원복
        TouchManager.Instance.SetInputMode(GameInputMode.Normal);

        // UI 처리: PlacementUI 숨기고 GNB 다시 표시
        CD.Core.UIToolkit.UIManager.Instance.HideUI<PlacementUI>();
        CD.Core.UIToolkit.UIManager.Instance.ShowUIAsync<GlobalNavigationBar>(CanvasType.HUD).Forget();
    }

    private Sprite CreatePlaceholderSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }
}
