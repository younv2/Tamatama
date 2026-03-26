using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

/// <summary>
/// 건물 배치 모드 시 나타나는 하단 조작 UI (UI Toolkit 버전)
/// </summary>
public class PlacementUI : BaseUI
{
    private Button m_ConfirmBtn;
    private Button m_CancelBtn;

    protected override void Awake()
    {
        base.Awake();
        
        m_ConfirmBtn = m_Root.Q<Button>("btn-confirm");
        m_CancelBtn = m_Root.Q<Button>("btn-cancel");

        if (m_ConfirmBtn != null) m_ConfirmBtn.clicked += OnClickConfirm;
        if (m_CancelBtn != null) m_CancelBtn.clicked += OnClickCancel;
    }

    public void SetConfirmButtonInteractable(bool _isInteractable)
    {
        m_ConfirmBtn?.SetEnabled(_isInteractable);
    }

    private void OnClickConfirm()
    {
        PlacementManager.Instance.OnConfirmPlacement();
    }

    private void OnClickCancel()
    {
        PlacementManager.Instance.CancelPlacement();
    }

    protected override void OnShow() { }
    protected override void OnHide() { }
}
