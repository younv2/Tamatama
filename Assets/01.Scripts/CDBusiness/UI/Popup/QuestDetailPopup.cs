using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestDetailPopup : BasePopup
{
    [Header("[UI Components - Info]")]
    [SerializeField] private TextUI m_TitleText;
    [SerializeField] private TextUI m_DescriptionText;
    [SerializeField] private TextUI m_ProgressText;
    [SerializeField] private Image m_ProgressFill;

    [Header("[UI Components - Rewards]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;

    [Header("[Controls]")]
    [SerializeField] private CDButton m_ShortcutBtn;

    private SimpleObjectPool<ItemSlot> m_RewardPool = new();

    public override void OnPopupInit()
    {
        m_RewardPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);
        m_ItemSlotPrefab.gameObject.SetActive(false);

        m_ShortcutBtn?.SetOnClickCallback((_) => {
            QuestManager.Instance.NavigateToActiveQuest();
            OnClose();
        });
    }

    public override void Show()
    {
        base.Show();
        UpdateUI();
    }

    public override void UpdateUI()
    {
        var quest = QuestManager.Instance.ActiveQuest;
        if (quest == null)
        {
            OnClose();
            return;
        }

        // 1. 텍스트 및 게이지 정보 (로컬라이징 연동)
        m_TitleText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.QuestTitle, quest.Id));
        m_DescriptionText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.QuestDesc, quest.Id));

        int currentProgress = DataManager.Instance.PlayerData.QuestProgress;
        m_ProgressText.SetTextOverride($"{currentProgress} / {quest.TargetValue}");
        if (m_ProgressFill != null)
        {
            m_ProgressFill.fillAmount = (float)currentProgress / quest.TargetValue;
        }

        // 2. 보상 목록 표시
        m_RewardPool.ReleaseAll();
        foreach (var reward in quest.Rewards)
        {
            var slot = m_RewardPool.Get();
            slot.SetItem(new BaseInventoryItemData { Id = reward.Key, Count = reward.Value });
            slot.Show();
        }
    }

    public override void Hide()
    {
        m_RewardPool.ReleaseAll();
        base.Hide();
    }
}
