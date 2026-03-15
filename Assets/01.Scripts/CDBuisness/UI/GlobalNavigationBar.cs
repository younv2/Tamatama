// [2026-03-15] AI로 작성됨
using CD.Core;
public enum GNBType { 
    None = -1,
    HatchStation,
    Citizen,

}

public class GlobalNavigationBar : BaseUI
{
    private CDToggleButtonGroup m_ToggleButtonGroup;
    private GNBType m_CurrentType = GNBType.None;
    private bool m_IsInternalChange = false; // 내부 변경 중인지 확인하는 플래그

    public override void OnInit()
    {
        m_ToggleButtonGroup = GetComponent<CDToggleButtonGroup>();

        m_ToggleButtonGroup.OnToggleChanged += OnToggleChanged;
        UIManager.Instance.OnPopupClosed += OnPopupClosed;
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.OnPopupClosed -= OnPopupClosed;
    }

    private void OnPopupClosed(BasePopup _popup)
    {
        // GNB가 직접 팝업을 바꾸는 중이라면 이 로직을 스킵함
        if (m_IsInternalChange) return;

        if (_popup is HatchStationPopup && m_CurrentType == GNBType.HatchStation ||
            _popup is TamaPopup && m_CurrentType == GNBType.Citizen)
        {
            m_CurrentType = GNBType.None;
            m_ToggleButtonGroup.DeselectAll();
        }
    }

    public override void UpdateUI()
    {
        UpdateUI(GNBType.None);
    }
    public void UpdateUI(GNBType _type)
    {
        if (_type != GNBType.None && m_CurrentType == _type) return;

        m_IsInternalChange = true; // 내부 교체 시작
        CloseCurrentPopup();

        m_CurrentType = _type;

        switch (_type)
        {
            case GNBType.None:
                CDLogger.Log("GNB 팝업 모두 닫힘", CDLogType.UI);
                break;

            case GNBType.HatchStation:
                UIManager.Instance.ShowPopup<HatchStationPopup>(CanvasType.HUD_Overlay);
                break;

            case GNBType.Citizen:
                UIManager.Instance.ShowPopup<TamaPopup>(CanvasType.HUD_Overlay);
                break;
        }
        m_IsInternalChange = false; // 내부 교체 종료
    }

    private void CloseCurrentPopup()
    {
        switch (m_CurrentType)
        {
            case GNBType.HatchStation:
                UIManager.Instance.ClosePopup<HatchStationPopup>(); 
                break;
            case GNBType.Citizen:
                UIManager.Instance.ClosePopup<TamaPopup>();
                break;
        }
    }

    public void OnToggleChanged(CDToggleButton _prev, CDToggleButton _cur)
    {
        if (_cur == null)
        {
            UpdateUI(GNBType.None);
            return;
        }

        GNBType targetType = (GNBType)m_ToggleButtonGroup.SelectedIndex;
        UpdateUI(targetType);
    }
}
