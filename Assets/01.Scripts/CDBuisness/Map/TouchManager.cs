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

    // 타마 픽업/클릭 관련 변수
    private TamaObject m_TargetTama; 
    private TamaObject m_PickedTama;
    private float m_ClickTime;
    private bool m_IsLongPressTriggered = false;

    [Header("Interaction Settings")]
    public float LongPressThreshold = 0.5f; // 0.5초 이상 누르면 픽업

    [Header("Camera Move Settings")]
    public float DragSpeed = 1.0f;
    public Vector2 MinBounds = new Vector2(-50, -50);
    public Vector2 MaxBounds = new Vector2(50, 50);

    [Header("Edge Panning Settings")]
    public float EdgeThreshold = 0.05f; // 화면 끝 5% 영역
    public float PanSpeed = 15.0f;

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
        // 카메라가 없거나 유효하지 않으면 다시 찾음
        if (m_MainCam == null)
        {
            m_MainCam = Camera.main;
        }
        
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

        // [중요] 줌 변경 후에도 즉시 카메라 위치 보정 (화면 밖으로 나가지 않게)
        ClampCameraPosition();
    }

    private void HandleNormalMode()
    {
        // 1. 드래그/픽업 시작
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Vector3 worldPos = GetMouseWorldPos();
            m_TargetTama = TamaManager.Instance.GetTamaAtPosition(worldPos, 0.8f);
            
            m_ClickTime = Time.time;
            m_IsLongPressTriggered = false;
            m_DragStartPos = Input.mousePosition;

            if (m_TargetTama != null)
            {
                CDLogger.Log($"[Touch] Target detected: {m_TargetTama.Data.Name} at {m_TargetTama.transform.position}", CDLogType.Gameplay);
                m_TargetTama.StopCurrentAction();
                m_TargetTama.PlayAnimation(PlayerState.IDLE);
            }
            else
            {
                m_IsDragging = true;
                m_CamStartPos = m_MainCam.transform.position;
            }
        }

        // 2. 드래그/픽업 중
        if (Input.GetMouseButton(0))
        {
            if (m_TargetTama != null && m_PickedTama == null)
            {
                if (Vector3.Distance(m_DragStartPos, Input.mousePosition) > 20f)
                {
                    m_TargetTama = null; 
                    m_IsDragging = true;
                    m_CamStartPos = m_MainCam.transform.position;
                    m_DragStartPos = Input.mousePosition;
                }
                else if (Time.time - m_ClickTime > LongPressThreshold)
                {
                    m_PickedTama = m_TargetTama;
                    CDLogger.Log($"[Touch] Picking up {m_PickedTama.Data.Name}", CDLogType.Gameplay);
                    m_PickedTama.OnPickedUp();
                    m_IsLongPressTriggered = true;
                }
            }

            if (m_PickedTama != null)
            {
                HandleTamaDragging();
            }
            else if (m_IsDragging)
            {
                HandleCameraDragging();
            }
        }

        // 3. 드래그/픽업 종료
        if (Input.GetMouseButtonUp(0))
        {
            if (m_PickedTama != null)
            {
                Vector3 finalPos = m_PickedTama.transform.position;
                CDLogger.Log($"[Touch] Dropping {m_PickedTama.Data.Name} at {finalPos}", CDLogType.Gameplay);
                m_PickedTama.OnDropped(finalPos);
                m_PickedTama = null;
            }
            else if (m_TargetTama != null)
            {
                if (!m_IsLongPressTriggered)
                {
                    OnMapClick();
                }
                m_TargetTama = null;
            }
            else if (m_IsDragging)
            {
                if (Vector3.Distance(m_DragStartPos, Input.mousePosition) < 10f)
                {
                    OnMapClick();
                }
                m_IsDragging = false;
            }
        }
    }

    private void HandleTamaDragging()
    {
        if (m_PickedTama == null) return;

        Vector3 worldPos = GetMouseWorldPos();
        worldPos.z = 0;
        m_PickedTama.transform.position = worldPos;

        // 화면 엣지 체크를 통한 카메라 이동
        Vector3 mousePos = Input.mousePosition;
        float screenW = Screen.width;
        float screenH = Screen.height;

        Vector3 moveDir = Vector3.zero;

        if (mousePos.x < screenW * EdgeThreshold) moveDir.x = -1;
        else if (mousePos.x > screenW * (1 - EdgeThreshold)) moveDir.x = 1;

        if (mousePos.y < screenH * EdgeThreshold) moveDir.y = -1;
        else if (mousePos.y > screenH * (1 - EdgeThreshold)) moveDir.y = 1;

        if (moveDir != Vector3.zero)
        {
            m_MainCam.transform.position += moveDir * PanSpeed * Time.deltaTime;
            ClampCameraPosition();
        }
    }

    private void HandleCameraDragging()
    {
        Vector3 currentMousePos = Input.mousePosition;
        Vector3 diff = currentMousePos - m_DragStartPos;

        float camSize = m_MainCam.orthographicSize;
        float screenHeight = Screen.height;
        
        float unitsPerPixel = (camSize * 2.0f) / screenHeight;
        Vector3 move = new Vector3(diff.x * unitsPerPixel * m_MainCam.aspect, 
                                    diff.y * unitsPerPixel, 0);

        Vector3 targetPos = m_CamStartPos - move;
        m_MainCam.transform.position = targetPos;
        
        ClampCameraPosition();
    }

    /// <summary>
    /// 카메라의 현재 줌 상태와 화면 비율을 계산하여 맵 밖으로 나가지 않도록 고정합니다.
    /// </summary>
    private void ClampCameraPosition()
    {
        if (m_MainCam == null) return;

        float camHeight = m_MainCam.orthographicSize;
        float camWidth = camHeight * m_MainCam.aspect;

        // 카메라가 움직일 수 있는 실제 범위 계산
        float minX = MinBounds.x + camWidth;
        float maxX = MaxBounds.x - camWidth;
        float minY = MinBounds.y + camHeight;
        float maxY = MaxBounds.y - camHeight;

        Vector3 targetPos = m_MainCam.transform.position;

        // 만약 줌을 너무 많이 해서 화면 크기가 맵보다 크다면 중앙에 고정
        if (minX > maxX) targetPos.x = (MinBounds.x + MaxBounds.x) / 2f;
        else targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);

        if (minY > maxY) targetPos.y = (MinBounds.y + MaxBounds.y) / 2f;
        else targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        targetPos.z = -10f;
        m_MainCam.transform.position = targetPos;
    }

    private void OnMapClick()
    {
        Vector3 worldPos = GetMouseWorldPos();
        
        // 1. 타마 감지 (거리 기반)
        var tama = TamaManager.Instance.GetTamaAtPosition(worldPos, 0.5f);
        if (tama != null)
        {
            CDLogger.Log($"타마 클릭됨: {tama.Data.Name}", CDLogType.UI);
            var popup = UIManager.Instance.ShowPopup<TamaDetailPopup>(CanvasType.GNB_Overlay);
            if (popup != null) popup.SetData(tama.Data);
            return;
        }

        // 2. 건물 감지 (그리드 기반)
        Vector2Int cellPos = GridManager.Instance.WorldToCell(worldPos);
        var entity = GridManager.Instance.GetEntityAt(cellPos);
        if (entity != null)
        {
            CDLogger.Log($"건물 클릭됨: {entity.EntityId}", CDLogType.UI);
            // 여기에 건물의 종류에 따른 팝업 호출 로직 추가 가능
            // 예: entity.OnClicked();
            return;
        }

        CDLogger.Log($"맵 빈 공간 클릭됨: {worldPos} (Cell: {cellPos})", CDLogType.Gameplay);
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
        if (m_MainCam == null) return Vector3.zero;

        Vector3 mousePos = Input.mousePosition;
        
        // Orthographic 카메라 기준 깊이값 보정
        mousePos.z = 10f; 
        
        Vector3 worldPos = m_MainCam.ScreenToWorldPoint(mousePos);
        worldPos.z = 0; 
        
        return worldPos;
    }
}
