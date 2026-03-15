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
        if (m_CurrentType == _type) return;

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
