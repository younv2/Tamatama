
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [SerializeField] private CDButton m_DungeonBtn;
    [SerializeField] private CDButton m_DungeonPreviewBtn;
    public override void OnInit()
    {
        m_DungeonBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
        });
        m_DungeonPreviewBtn.SetOnClickCallback((_) => {
            var popup = UIManager.Instance.ShowPopup<DungeonMiniMapPopup>(CanvasType.HUD_Overlay);
            popup.Init();
        });
    }

    public override void UpdateUI()
    {
        
    }
}
