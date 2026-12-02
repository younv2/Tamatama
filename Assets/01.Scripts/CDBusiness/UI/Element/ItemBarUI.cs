using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

/// <summary>
/// 특정 아이템의 아이콘과 보유량을 보여주는 범용 재화/아이템 바 UI
/// </summary>
public class ItemBarUI : BaseUI, IPoolable
{
    [Header("[Settings]")]
    [SerializeField] private string m_TargetItemId = "gold";
    [SerializeField] private bool m_UseComma = true;

    [Header("[UI Components]")]
    [SerializeField] private Image m_IconImage;
    [SerializeField] private TextUI m_CountText;

    public string TargetItemId => m_TargetItemId;

    public override void OnInit()
    {
        RefreshIcon();
        UpdateUI();
    }

    public override void Show()
    {
        base.Show();
        EventBus.Subscribe<InventoryUpdateEvent>(OnInventoryUpdated);
    }

    public override void Hide()
    {
        base.Hide();
        EventBus.Unsubscribe<InventoryUpdateEvent>(OnInventoryUpdated);
    }

    public void SetTargetItem(string _itemId, bool _useComma = true)
    {
        m_TargetItemId = _itemId;
        m_UseComma = _useComma;
        RefreshIcon();
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_CountText == null) return;

        long currentCount = PlayerInventoryUtil.GetItemCount(m_TargetItemId);
        m_CountText.SetTextOverride(m_UseComma ? currentCount.ToString("N0") : currentCount.ToString());
    }

    private void RefreshIcon()
    {
        if (m_IconImage == null) return;

        var meta = ItemMetaDataUtil.GetItemMetaData(m_TargetItemId);
        if (meta == null)
        {
            CDLogger.LogWarning($"[ItemBarUI] 아이템 데이터를 찾을 수 없습니다: {m_TargetItemId}");
            return;
        }

        if (!string.IsNullOrEmpty(meta.IconImagePath))
        {
            LoadIconAsync(meta.IconImagePath).Forget();
        }
        else
        {
            CDLogger.LogWarning($"[ItemBarUI] 아이콘 경로가 비어있습니다: {m_TargetItemId}");
        }
    }

    private async UniTaskVoid LoadIconAsync(string _path)
    {
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_path);
        if (sprite != null)
        {
            if (m_IconImage != null) m_IconImage.sprite = sprite;
        }
        else
        {
            CDLogger.LogError($"[ItemBarUI] 아이콘 로드 실패: {_path}");
        }
    }

    private void OnInventoryUpdated(InventoryUpdateEvent _eventData)
    {
        // 특정 아이템이 갱신되었거나 전체 갱신일 때 업데이트
        if (string.IsNullOrEmpty(_eventData.UpdatedItemId) || _eventData.UpdatedItemId == m_TargetItemId)
        {
            UpdateUI();
        }
    }

    public void OnRelease()
    {
        m_TargetItemId = string.Empty;
        if (m_IconImage != null) m_IconImage.sprite = null;
        if (m_CountText != null) m_CountText.SetTextOverride(string.Empty);
    }
}
