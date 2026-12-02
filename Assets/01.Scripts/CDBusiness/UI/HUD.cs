
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [Header("[Sub UI]")]
    [SerializeField] private ProfileUI m_ProfileUI;
    [SerializeField] private ItemBars m_ItemBars;

    [Header("[Buttons]")]
    [SerializeField] private CDButton m_DungeonBtn;
    [SerializeField] private CDButton m_DungeonPreviewBtn;
    [SerializeField] private CDButton m_EncyclopediaBtn;
    [SerializeField] private CDButton m_VillageHistoryBtn;
    [SerializeField] private QuestTrackerUI m_QuestTracker;


    public override void OnInit()
    {
        SetButtonCallback();
        InitItemBars();
        
        if (m_QuestTracker != null) m_QuestTracker.Init();

        UpdateUI();
    }
    private void SetButtonCallback()
    {
        m_DungeonBtn.SetOnClickCallback((_) => {
            if (ContentUnlockUtil.IsUnlocked("HUD_Dungeon", true))
            {
                UIManager.Instance.ShowPopup<DungeonListPopup>(CanvasType.HUD_Overlay);
            }
        });
        m_DungeonPreviewBtn.SetOnClickCallback((_) => {
            if (ContentUnlockUtil.IsUnlocked("HUD_Dungeon", true))
            {
                UIManager.Instance.ShowPopup<DungeonMiniMapPopup>(CanvasType.HUD_Overlay);
            }
        });
        m_EncyclopediaBtn.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<EncyclopediaPopup>(CanvasType.HUD_Overlay);
        });
        m_VillageHistoryBtn?.SetOnClickCallback((_) => {
            UIManager.Instance.ShowPopup<VillageHistoryPopup>(CanvasType.HUD_Overlay);
        });
    }

    private void InitItemBars()
    {
        if (m_ItemBars == null)
            return;
        m_ItemBars.Init();
        m_ItemBars.AddBar(GlobalData.ID.Gold);
        m_ItemBars.AddBar(GlobalData.ID.Diamond);
    }
    public override void UpdateUI()
    {
        var pData = DataManager.Instance?.PlayerData;
        if (pData == null) return;

        if (m_ProfileUI != null) m_ProfileUI.UpdateUI();
    }
}
