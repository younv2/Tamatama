
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [SerializeField] private BaseButton m_HatchStationBtn;

    public override void OnInit()
    {
        m_HatchStationBtn.SetOnClickCallback((_) => UIManager.Instance.ShowPopup<HatchStationPopup>(CanvasType.Overlay));
    }

    public override void UpdateUI()
    {
    }
}
