using UnityEngine;
using UnityEngine.UIElements;
using System;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;

public class GlobalNavigationBar : BaseUI
{
    private GNBType m_CurrentType = GNBType.None;
    private bool m_IsInternalChange = false;

    // 탭 이름과 GNBType 매핑
    private Dictionary<string, GNBType> m_TabNameToTypeMap;
    // GNBType과 팝업 타입 매핑
    private Dictionary<GNBType, Type> m_GnbToPopupMap;
    // 활성화된 버튼들 보관
    private Dictionary<GNBType, Button> m_TabButtons;

    protected override void Awake()
    {
        base.Awake();
        InitMaps();
        BindEvents();
    }

    private void InitMaps()
    {
        m_TabNameToTypeMap = new Dictionary<string, GNBType>
        {
            { "tab-building", GNBType.Building },
            { "tab-tama", GNBType.Tama },
            { "tab-hatch", GNBType.HatchStation },
            { "tab-shop", GNBType.Shop },
            { "tab-inventory", GNBType.Inventory }
        };

        m_GnbToPopupMap = new Dictionary<GNBType, Type>
        {
            { GNBType.Building, typeof(BuildingPopup) },
            { GNBType.Tama, typeof(TamaPopup) },
            { GNBType.HatchStation, typeof(HatchStationPopup) },
            { GNBType.Shop, typeof(ShopPopup) },
            { GNBType.Inventory, typeof(InventoryPopup) }
        };

        m_TabButtons = new Dictionary<GNBType, Button>();
        foreach (var pair in m_TabNameToTypeMap)
        {
            var btn = m_Root.Q<Button>(pair.Key);
            if (btn != null) m_TabButtons.Add(pair.Value, btn);
        }
    }

    private void BindEvents()
    {
        foreach (var pair in m_TabButtons)
        {
            pair.Value.clicked += () => OnClickTab(pair.Key);
        }

        // 팝업이 닫힐 때 탭 선택 해제 이벤트 연결
        UIManager.Instance.OnPopupClosed += OnPopupClosed;
    }

    private void OnClickTab(GNBType _type)
    {
        if (m_CurrentType == _type)
        {
            // 이미 선택된 탭을 다시 누르면 닫기
            UpdateUI(GNBType.None);
            return;
        }

        UpdateUI(_type);
    }

    public void UpdateUI(GNBType _type)
    {
        m_IsInternalChange = true;

        // 1. 기존 팝업 닫기
        if (m_CurrentType != GNBType.None && m_GnbToPopupMap.TryGetValue(m_CurrentType, out var prevType))
        {
            InvokeClosePopup(prevType);
        }

        // 2. 버튼 스타일 갱신
        UpdateTabStyles(_type);

        m_CurrentType = _type;

        // 3. 새 팝업 열기
        if (_type != GNBType.None && m_GnbToPopupMap.TryGetValue(_type, out var nextType))
        {
            InvokeShowPopup(nextType);
        }

        m_IsInternalChange = false;
    }

    private void UpdateTabStyles(GNBType _selectedType)
    {
        foreach (var pair in m_TabButtons)
        {
            if (pair.Key == _selectedType)
                pair.Value.AddToClassList("selected");
            else
                pair.Value.RemoveFromClassList("selected");
        }
    }

    private void OnPopupClosed(BasePopup _popup)
    {
        if (m_IsInternalChange) return;

        // 닫힌 팝업이 현재 탭과 일치하면 선택 해제
        if (m_GnbToPopupMap.TryGetValue(m_CurrentType, out var currentPopupType))
        {
            if (_popup.GetType() == currentPopupType)
            {
                m_CurrentType = GNBType.None;
                UpdateTabStyles(GNBType.None);
            }
        }
    }

    // Type 기반 호출을 위한 헬퍼
    private void InvokeShowPopup(Type _type)
    {
        var method = typeof(UIManager).GetMethod("ShowPopupAsync");
        var generic = method.MakeGenericMethod(_type);
        generic.Invoke(UIManager.Instance, new object[] { CanvasType.HUD_Overlay, null });
    }

    private void InvokeClosePopup(Type _type)
    {
        var method = typeof(UIManager).GetMethod("ClosePopup", new Type[] { });
        var generic = method.MakeGenericMethod(_type);
        generic.Invoke(UIManager.Instance, null);
    }

    protected override void OnShow() { }
    protected override void OnHide() { }
}
