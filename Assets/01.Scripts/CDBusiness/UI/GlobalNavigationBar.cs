// [2026-03-15] AI로 작성됨
using CD.Core;
using System;
using System.Collections.Generic;

public class GlobalNavigationBar : BaseUI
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
            { GNBType.Building, typeof(BuildingPopup) },
            { GNBType.Tama, typeof(TamaPopup) },
            { GNBType.HatchStation, typeof(HatchStationPopup) },
            { GNBType.Shop, typeof(ShopPopup) },
            { GNBType.Inventory, typeof(InventoryPopup) }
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
        // 동일한 탭이거나, 초기화(None) 상태에서 다시 None을 호출하는 경우 무시
        if (m_CurrentType == _type) return;

        m_IsInternalChange = true;
        
        // [수정] 
        // 1. 다른 탭으로 이동할 때는 모든 기존 팝업을 닫아 깨끗한 상태로 시작
        if (_type != GNBType.None)
        {
            UIManager.Instance.CloseAllPopups();
        }
        // 2. 유저가 현재 탭을 다시 눌러서 끄는 상황(None으로 변경)이라면
        // 스토리 다이얼로그 등을 보호하기 위해 전체가 아닌 '현재 GNB 관련 팝업'만 닫음
        else if (m_CurrentType != GNBType.None)
        {
            if (m_GnbToPopupMap.TryGetValue(m_CurrentType, out var prevPopupType))
            {
                UIManager.Instance.ClosePopup(prevPopupType);
            }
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

        // [추가] 해금 여부 체크
        string contentKey = $"GNB_{targetType}";
        if (!ContentUnlockUtil.IsUnlocked(contentKey, true))
        {
            m_ToggleButtonGroup.DeselectAll(); // 선택 해제
            UpdateUI(GNBType.None); // 팝업 닫기/초기화
            return;
        }

        UpdateUI(targetType);
    }
}
