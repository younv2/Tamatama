
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [SerializeField] private CDButton m_DungeonBtn;
    public override void OnInit()
    {
        m_DungeonBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
        });
    }

    public override void UpdateUI()
    {
        
    }
}
