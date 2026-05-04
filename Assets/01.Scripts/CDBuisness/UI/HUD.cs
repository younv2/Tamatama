
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [Header("[Sub UI]")]
    [SerializeField] private ProfileUI m_ProfileUI;
    [SerializeField] private ItemBars itemBars;

    [Header("[Buttons]")]
    [SerializeField] private CDButton m_DungeonBtn;
    [SerializeField] private CDButton m_DungeonPreviewBtn;
    [SerializeField] private CDButton m_EncyclopediaBtn;


    public override void OnInit()
    {
        SetButtonCallback();
        InitItemBars();
        UpdateUI();
    }
    private void SetButtonCallback()
    {
        m_DungeonBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
        });
        m_DungeonPreviewBtn.SetOnClickCallback((_) => {
            var popup = UIManager.Instance.ShowPopup<DungeonMiniMapPopup>(CanvasType.HUD_Overlay);
            popup.Init();
        });
        m_EncyclopediaBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<EncyclopediaPopup>(CanvasType.HUD_Overlay);
        });
    }

    private void InitItemBars()
    {
        if (itemBars == null)
            return;
        itemBars.Init();
        itemBars.AddBar("gold");
    }
    public override void UpdateUI()
    {
        var pData = DataManager.Instance?.PlayerData;
        if (pData == null) return;

        if (m_ProfileUI != null) m_ProfileUI.UpdateUI();
    }
}
