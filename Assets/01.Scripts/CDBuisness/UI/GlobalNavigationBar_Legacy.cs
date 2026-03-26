/*
using CD.Core;
using CD.Core.UGUI;
using System;
using System.Collections.Generic;

public class GlobalNavigationBar_Legacy : BaseUI
{
    private CDToggleButtonGroup m_ToggleButtonGroup;
    private GNBType m_CurrentType = GNBType.None;
    private bool m_IsInternalChange = false;

    // GNB 타입별 연결될 팝업 타입 맵
    private Dictionary<GNBType, Type> m_GnbToPopupMap;
    private Dictionary<Type, GNBType> m_PopupToGnbMap;

    public override void OnInit()
    {
        m_ToggleButtonGroup = GetComponent<CDToggleButtonGroup>();

        InitMaps();

        m_ToggleButtonGroup.OnToggleChanged += OnToggleChanged;
        UIManager.Instance.OnPopupClosed += OnPopupClosed;
    }

    private void InitMaps()
    {
        m_GnbToPopupMap = new Dictionary<GNBType, Type>
        {
            { GNBType.Building, typeof(BuildingPopup_Legacy) },
            { GNBType.Tama, typeof(TamaPopup_Legacy) },
            { GNBType.HatchStation, typeof(HatchStationPopup_Legacy) },
            { GNBType.Shop, typeof(ShopPopup_Legacy) },
            { GNBType.Inventory, typeof(InventoryPopup_Legacy) }
        };

        m_PopupToGnbMap = new Dictionary<Type, GNBType>();
        foreach (var pair in m_GnbToPopupMap)
        {
            m_PopupToGnbMap.Add(pair.Value, pair.Key);
        }
    }

    private void OnDestroy()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.OnPopupClosed -= OnPopupClosed;
    }

    private void OnPopupClosed(BasePopup _popup)
    {
        if (m_IsInternalChange) return;

        Type popupType = _popup.GetType();
        if (m_PopupToGnbMap.TryGetValue(popupType, out var gnbType))
        {
            if (m_CurrentType == gnbType)
            {
                m_CurrentType = GNBType.None;
                m_ToggleButtonGroup.DeselectAll();
            }
        }
    }

    public override void UpdateUI()
    {
        UpdateUI(GNBType.None);
    }

    public void UpdateUI(GNBType _type)
    {
        if (_type != GNBType.None && m_CurrentType == _type) return;

        m_IsInternalChange = true;
        
        // 현재 열린 팝업 닫기
        if (m_CurrentType != GNBType.None && m_GnbToPopupMap.TryGetValue(m_CurrentType, out var prevPopupType))
        {
            UIManager.Instance.ClosePopup(prevPopupType);
        }

        m_CurrentType = _type;

        // 새 팝업 열기
        if (_type != GNBType.None && m_GnbToPopupMap.TryGetValue(_type, out var nextPopupType))
        {
            UIManager.Instance.ShowPopup(nextPopupType, CanvasType.HUD_Overlay);
        }

        m_IsInternalChange = false;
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
*/
