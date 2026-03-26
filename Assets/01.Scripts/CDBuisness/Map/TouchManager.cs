using UnityEngine;
using UnityEngine.EventSystems;
using CD.Core;
using Cysharp.Threading.Tasks;

public enum GameInputMode
{
    None,
    Normal,
    Placement
}

/// <summary>
/// 모든 터치 입력을 중앙에서 관리하고 현재 모드에 따라 적절한 시스템에 전달
/// </summary>
public class TouchManager : MonoSingleton<TouchManager>
{
    private GameInputMode m_InputMode = GameInputMode.Normal;
    public GameInputMode CurrentMode => m_InputMode;

    private Camera m_MainCam;

    private void Start()
    {
        m_MainCam = Camera.main;
    }

    public void SetInputMode(GameInputMode _mode)
    {
        m_InputMode = _mode;
        CDLogger.Log($"입력 모드 변경: {_mode}", CDLogType.System);
    }

    private void Update()
    {
        // 1. UI 위를 터치 중이라면 맵 터치 로직 무시
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // 모바일 환경에서는 Input.GetTouch(0).fingerId를 넘겨줘야 할 수도 있음
            return;
        }

        // 2. 현재 모드에 따른 분기 처리
        switch (m_InputMode)
        {
            case GameInputMode.Normal:
                HandleNormalMode();
                break;
            case GameInputMode.Placement:
                HandlePlacementMode();
                break;
        }
    }

    private void HandleNormalMode()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 타마 클릭이나 맵 상호작용 체크
            Vector3 worldPos = GetMouseWorldPos();
            Vector2Int cellPos = GridManager.Instance.WorldToCell(worldPos);
            
            var entity = GridManager.Instance.GetEntityAt(cellPos);
            if (entity is BuildingObject building)
            {
                CDLogger.Log($"건물 클릭됨: {building.EntityId}", CDLogType.Gameplay);
                CD.Core.UIToolkit.UIManager.Instance.ShowPopupAsync<BuildingDetailPopup>().ContinueWith(popup =>
                {
                    popup?.SetData(building);
                });
            }
            else
            {
                CDLogger.Log($"맵 터치됨: {worldPos} (Cell: {cellPos})", CDLogType.Gameplay);
            }
        }
    }

    private void HandlePlacementMode()
    {
        Vector3 worldPos = GetMouseWorldPos();
        
        // 배치 매니저에게 현재 마우스 좌표 전달 (프리뷰 이동용)
        PlacementManager.Instance.OnUpdatePlacement(worldPos);

        if (Input.GetMouseButtonDown(0))
        {
            // 클릭 시 배치 시도
            PlacementManager.Instance.OnConfirmPlacement();
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f; // 카메라와의 거리
        return m_MainCam.ScreenToWorldPoint(mousePos);
    }
}
