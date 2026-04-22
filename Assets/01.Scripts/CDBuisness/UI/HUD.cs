
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [SerializeField] private CDButton m_DungeonBtn;
    [SerializeField] private CDButton m_DungeonPreviewBtn;
    [SerializeField] private TextUI m_GoldText;

    public override void OnInit()
    {
        m_DungeonBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
        });
        m_DungeonPreviewBtn.SetOnClickCallback((_) => {
            var popup = UIManager.Instance.ShowPopup<DungeonMiniMapPopup>(CanvasType.HUD_Overlay);
            popup.Init();
        });

        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_GoldText != null && DataManager.Instance?.PlayerData != null)
        {
            m_GoldText.text = DataManager.Instance.PlayerData.Gold.ToString("N0");
        }
    }
}
