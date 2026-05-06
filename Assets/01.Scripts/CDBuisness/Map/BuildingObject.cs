using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

/// <summary>
/// 그리드 위에 설치되는 실제 건물 오브젝트
/// </summary>
public class BuildingObject : GridEntity
{
    private SpriteRenderer m_Renderer;
    private BuildingData m_BuildingData;
    public BuildingData BuildingData => m_BuildingData;

    public bool IsPreview { get; private set; } = false;

    private void Awake()
    {
        m_Renderer = GetComponentInChildren<SpriteRenderer>();
        if (m_Renderer == null) m_Renderer = gameObject.AddComponent<SpriteRenderer>();
    }

    public void Init(BuildingData _data)
    {
        m_BuildingData = _data;
        EntityId = _data.Id;
        Size = _data.SettingData.GetSize();
        IsWalkable = _data.SettingData.IsWalkable;

        RefreshVisual().Forget();
    }

    public async UniTaskVoid RefreshVisual()
    {
        if (m_BuildingData == null || m_Renderer == null) return;

        string path = m_BuildingData.SettingData.SpritePath;
        if (string.IsNullOrEmpty(path)) return;

        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(path);
        if (sprite != null)
        {
            m_Renderer.sprite = sprite;
        }
    }
    /// <summary>
    /// 배치 모드일 때의 시각적 피드백 (반투명, 색상 변경 등)
    /// </summary>
    public void SetPreviewMode(bool _isInvalid)
    {
        IsPreview = true;
        if (m_Renderer == null) return;
        
        // 설치 불가능할 때는 붉은색, 가능할 때는 반투명 흰색
        m_Renderer.color = _isInvalid ? new Color(1f, 0.3f, 0.3f, 0.6f) : new Color(1f, 1f, 1f, 0.6f);
    }

    public override void OnPlaced(Vector2Int _origin)
    {
        base.OnPlaced(_origin);
        IsPreview = false;
        if (m_Renderer != null)
        {
            m_Renderer.color = Color.white; // 불투명 원색으로 복구
        }
    }

    public override void OnClicked()
    {
        if (IsPreview) return;

        var popup = UIManager.Instance.ShowPopup<BuildingDetailPopup>(CanvasType.HUD_Overlay);
        if (popup != null)
        {
            popup.SetData(this);
        }
    }
}
