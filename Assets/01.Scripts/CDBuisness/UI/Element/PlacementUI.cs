using UnityEngine;
using UnityEngine.UI;
using CD.Core;
using CD.Core.UGUI;

/// <summary>
/// 건물 배치 모드 시 나타나는 하단 조작 UI
/// </summary>
public class PlacementUI : BaseUI
{
    [SerializeField] private Button m_ConfirmButton;
    [SerializeField] private Button m_CancelButton;

    public override void OnInit()
    {
        m_ConfirmButton.onClick.AddListener(OnClickConfirm);
        m_CancelButton.onClick.AddListener(OnClickCancel);
    }

    public override void UpdateUI()
    {
        // 실시간으로 설치 가능 여부에 따라 확인 버튼 활성화/비활성화 가능
        // (필요 시 PlacementManager에서 호출)
    }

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
