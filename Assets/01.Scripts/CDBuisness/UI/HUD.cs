using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

/// <summary>
/// 게임 화면 상단 상주형 UI (재화 정보 등)
/// </summary>
public class HUD : BaseUI
{
    private Label m_GoldLabel;
    private Label m_GemLabel;

    protected override void Awake()
    {
        base.Awake();
        m_GoldLabel = m_Root.Q<Label>("label-gold");
        m_GemLabel = m_Root.Q<Label>("label-gem");
    }

    protected override void OnShow()
    {
        UpdateUI();
    }

    public override void UpdateUI()
    {
        // TODO: PlayerData에서 실제 재화 정보 가져오기
        // m_GoldLabel.text = DataManager.Instance.PlayerData.Gold.ToString("N0");
    }

    protected override void OnHide() { }
}
