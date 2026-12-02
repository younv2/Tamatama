using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Linq;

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
    public void StartPlacement(string _buildingId, Vector2Int _size, string _spritePath)
    {
        // 1. 기존 프리뷰 제거
        if (m_CurrentPreview != null) Object.Destroy(m_CurrentPreview.gameObject);

        // 2. 새로운 건물 프리뷰 생성
        GameObject go = new GameObject($"Preview_{_buildingId}");
        m_CurrentPreview = go.AddComponent<BuildingObject>();
        m_CurrentPreview.EntityId = _buildingId;
        m_CurrentPreview.Size = _size;

        // [수정] 풀 경로를 사용하여 실제 스프라이트 로드
        LoadBuildingSpriteAsync(go, _spritePath).Forget();

        m_IsPlacementMode = true;

        // [추가] 배치 모드 진입 시 UI 숨김
        UIManager.Instance.HideUI<GlobalNavigationBar>();
        UIManager.Instance.HideUI<HUD>();

        // 터치 매니저 모드 변경
        TouchManager.Instance.SetInputMode(GameInputMode.Placement);

        CDLogger.Log($"배치 모드 시작: {_buildingId} (Size: {_size})", CDLogType.Gameplay);
    }

    private async UniTaskVoid LoadBuildingSpriteAsync(GameObject _go, string _spritePath)
    {
        var sr = _go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = _go.AddComponent<SpriteRenderer>();

        // 시트의 풀 어드레서블 경로로 로드
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_spritePath);
        if (sprite != null && sr != null)
        {
            sr.sprite = sprite;
        }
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
    }

    /// <summary>
    /// TouchManager에 의해 터치 시 호출됨
    /// </summary>
    public void OnConfirmPlacement()
    {
        if (!m_IsPlacementMode || m_CurrentPreview == null) return;

        Vector2Int cellPos = GridManager.Instance.WorldToCell(m_CurrentPreview.transform.position);

        if (GridManager.Instance.CanPlace(cellPos, m_CurrentPreview.Size))
        {
            // [추가] 실제 배치 시점에 데이터 생성 및 초기화 (신규 건물은 Level 1)
            var settingData = DataManager.Instance.GameData.BuildingSettingData.GetLevelData(m_CurrentPreview.EntityId, 1);
            if (settingData != null)
            {
                // [추가] 최종 갯수 제한 체크
                if (settingData.MaxCount > 0)
                {
                    int currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == settingData.Id);
                    if (currentCount >= settingData.MaxCount)
                    {
                        UIManager.Instance.ShowToastMessage(LocalizingManager.Instance.GetText(LocalizationCategory.Common, "BuildingLimitReached"));
                        CancelPlacement();
                        return;
                    }
                }

                var saveData = new BuildingSaveData { BuildingId = settingData.Id, Origin = cellPos, Level = 1 };
                var buildingData = new BuildingData(saveData, settingData);
                m_CurrentPreview.Init(buildingData);
            }

            if (GridManager.Instance.PlaceEntity(m_CurrentPreview, cellPos))
            {
                CDLogger.Log($"건물 배치 성공: {cellPos}", CDLogType.Gameplay);
                
                // [추가] 건물 배치 이벤트 발행
                EventBus.Publish(new BuildingPlacedEvent { 
                    BuildingId = m_CurrentPreview.EntityId, 
                    Position = cellPos 
                });

                m_CurrentPreview = null;
                m_IsPlacementMode = false;
                
                // 터치 매니저 모드 원복
                TouchManager.Instance.SetInputMode(GameInputMode.Normal);

                // [추가] UI 복구
                RestoreUI();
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
        m_IsPlacementMode = false;
        TouchManager.Instance.SetInputMode(GameInputMode.Normal);
        
        // [추가] UI 복구
        RestoreUI();

        CDLogger.Log("배치 모드 취소", CDLogType.Gameplay);
    }

    private void RestoreUI()
    {
        UIManager.Instance.ShowUI<GlobalNavigationBar>(CanvasType.GNB);
        UIManager.Instance.ShowUI<HUD>(CanvasType.HUD);
    }

    private Sprite CreatePlaceholderSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }
}
