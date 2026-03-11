
using CD.Core;
using UnityEngine;
using UnityEngine.UIElements;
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
                CDLogger.Log("주민 팝업 띄우기", CDLogType.UI);
                // UIManager.Instance.ShowPopup<CitizenPopup>(CanvasType.HUD_Overlay);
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
                // UIManager.Instance.ClosePopup<CitizenPopup>();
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
