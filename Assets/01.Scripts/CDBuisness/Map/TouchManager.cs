using UnityEngine;
using UnityEngine.EventSystems;
using CD.Core;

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
    
    // 카메라 드래그 관련 변수
    private Vector3 m_DragStartPos;
    private Vector3 m_CamStartPos;
    private bool m_IsDragging = false;

    [Header("Camera Move Settings")]
    public float DragSpeed = 1.0f;
    public Vector2 MinBounds = new Vector2(-50, -50);
    public Vector2 MaxBounds = new Vector2(50, 50);

    [Header("Camera Zoom Settings")]
    public float ZoomSpeed = 5.0f;
    public float MinZoom = 3.0f;
    public float MaxZoom = 15.0f;
    private float m_TargetZoom;

    private void Start()
    {
        m_MainCam = Camera.main;
        if (m_MainCam == null)
        {
            CDLogger.LogError("메인 카메라를 찾을 수 없습니다.");
            return;
        }
        m_TargetZoom = m_MainCam.orthographicSize;
    }

    public void SetInputMode(GameInputMode _mode)
    {
        m_InputMode = _mode;
        CDLogger.Log($"입력 모드 변경: {_mode}", CDLogType.System);
    }

    private void Update()
    {
        if (m_MainCam == null) return;

        // 1. 줌 처리 (모든 모드에서 공통으로 지원하는 것이 편함)
        HandleZoom();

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

    private void HandleZoom()
    {
        // PC: 마우스 휠 줌
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            m_TargetZoom -= scroll * ZoomSpeed * 2f;
        }

        // 모바일: 핀치 줌 (두 손가락)
        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;
            m_TargetZoom += deltaMagnitudeDiff * 0.01f * ZoomSpeed;
        }

        // 줌 범위 제한 및 부드러운 적용
        m_TargetZoom = Mathf.Clamp(m_TargetZoom, MinZoom, MaxZoom);
        m_MainCam.orthographicSize = Mathf.Lerp(m_MainCam.orthographicSize, m_TargetZoom, Time.deltaTime * 10f);
    }

    private void HandleNormalMode()
    {
        // 1. 드래그 시작 (UI 위가 아닐 때만)
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            m_IsDragging = true;
            m_DragStartPos = Input.mousePosition;
            m_CamStartPos = m_MainCam.transform.position;
        }

        // 2. 드래그 중
        if (m_IsDragging && Input.GetMouseButton(0))
        {
            Vector3 currentMousePos = Input.mousePosition;
            Vector3 diff = currentMousePos - m_DragStartPos;

            float camSize = m_MainCam.orthographicSize;
            float screenHeight = Screen.height;
            
            Vector3 move = new Vector3(diff.x / screenHeight * camSize * 2 * m_MainCam.aspect, 
                                       diff.y / screenHeight * camSize * 2, 0);

            Vector3 targetPos = m_CamStartPos - move;

            targetPos.x = Mathf.Clamp(targetPos.x, MinBounds.x, MaxBounds.x);
            targetPos.y = Mathf.Clamp(targetPos.y, MinBounds.y, MaxBounds.y);
            targetPos.z = -10f;

            m_MainCam.transform.position = targetPos;
        }

        // 3. 드래그 종료
        if (Input.GetMouseButtonUp(0))
        {
            if (m_IsDragging)
            {
                if (Vector3.Distance(m_DragStartPos, Input.mousePosition) < 10f)
                {
                    OnMapClick();
                }
                m_IsDragging = false;
            }
        }
    }

    private void OnMapClick()
    {
        Vector3 worldPos = GetMouseWorldPos();
        CDLogger.Log($"맵 클릭됨: {worldPos}", CDLogType.Gameplay);
    }

    private void HandlePlacementMode()
    {
        Vector3 worldPos = GetMouseWorldPos();
        PlacementManager.Instance.OnUpdatePlacement(worldPos);

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            PlacementManager.Instance.OnConfirmPlacement();
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f;
        return m_MainCam.ScreenToWorldPoint(mousePos);
    }
}
