using CD.Core;
using UnityEngine;

/// <summary>
/// 유저 인벤토리 팝업
/// 전체 탭 및 아이템 타입별(Goods, Egg, Build 등) 탭 지원
/// </summary>
public class InventoryPopup : BasePopup
{
    [Header("[Navigation]")]
    [SerializeField] private TabPageController m_TabController;

    [Header("[Economy Info]")]
    [SerializeField] private ItemBars m_ItemBars;

    public override void OnPopupInit()
    {
        // 탭 변경 시 UI 갱신 연동
        if (m_TabController != null)
        {
            m_TabController.OnPageChangedAfterCallBack += OnPageChanged;
        }

        // 기본적으로 골드 바 표시
        if (m_ItemBars != null)
        {
            m_ItemBars.Init(); // 명시적 초기화 (풀 생성)
            m_ItemBars.AddBar(GlobalData.ID.Gold);
        }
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

    public override void UpdateUI()
    {
        // 현재 활성화된 페이지 갱신
        if (m_TabController != null && m_TabController.CurrentPage != null)
        {
            m_TabController.CurrentPage.UpdateUI();
        }
    }

    private void OnInventoryUpdated(InventoryUpdateEvent _eventData)
    {
        UpdateUI();
    }

    private void OnPageChanged(TabPageController _controller, TabPage _prev, TabPage _next)
    {
        if (_next != null)
        {
            _next.UpdateUI();
        }
    }

    private void OnDestroy()
    {
        if (m_TabController != null)
        {
            m_TabController.OnPageChangedAfterCallBack -= OnPageChanged;
        }
    }
}
