
using CD.Core;
using UnityEngine;

public class HUD : BaseUI
{
    [Header("[Sub UI]")]
    [SerializeField] private ProfileUI m_ProfileUI;

    [Header("[User Resources]")]
    [SerializeField] private TextUI m_GoldText;

    [Header("[Buttons]")]
    [SerializeField] private CDButton m_DungeonBtn;
    [SerializeField] private CDButton m_DungeonPreviewBtn;
    [SerializeField] private CDButton m_EncyclopediaBtn;

    public override void OnInit()
    {
        // ... (Click callbacks)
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

        UpdateUI();
    }

    public override void UpdateUI()
    {
        var pData = DataManager.Instance?.PlayerData;
        if (pData == null) return;

        // 1. 자원 정보
        if (m_GoldText != null) m_GoldText.text = pData.Gold.ToString("N0");

        // 2. 프로필 Sub UI 업데이트
        if (m_ProfileUI != null) m_ProfileUI.UpdateUI();
    }
}
