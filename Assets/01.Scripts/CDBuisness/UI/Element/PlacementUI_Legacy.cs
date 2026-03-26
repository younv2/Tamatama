/*
using UnityEngine;
using UnityEngine.UI;
using CD.Core;
using CD.Core.UGUI;

public class PlacementUI_Legacy : BaseUI
{
    [SerializeField] private Button m_ConfirmButton;
    [SerializeField] private Button m_CancelButton;

    public override void OnInit()
    {
        m_ConfirmButton.onClick.AddListener(OnClickConfirm);
        m_CancelButton.onClick.AddListener(OnClickCancel);
    }

    public override void UpdateUI() { }

    public void SetConfirmButtonInteractable(bool _isInteractable)
    {
        m_ConfirmButton.interactable = _isInteractable;
    }

    private void OnClickConfirm()
    {
        PlacementManager.Instance.OnConfirmPlacement();
    }

    private void OnClickCancel()
    {
        PlacementManager.Instance.CancelPlacement();
    }
}
*/
