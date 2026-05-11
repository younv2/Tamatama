using CD.Core;
using UnityEngine;
using System.Collections.Generic;

public class VillageHistoryPopup : BasePopup
{
    [SerializeField] private VillageHistoryLogSlot m_LogSlotPrefab;
    [SerializeField] private Transform m_LogContainer;

    private SimpleObjectPool<VillageHistoryLogSlot> m_LogPool = new();

    public override void OnPopupInit()
    {
        m_LogPool.Init(m_LogSlotPrefab, m_LogContainer);
        m_LogSlotPrefab.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        UpdateUI();
    }

    public override void UpdateUI()
    {
        m_LogPool.ReleaseAll();

        var logs = VillageHistoryManager.Instance.Logs;
        foreach (var log in logs)
        {
            var slot = m_LogPool.Get();
            slot.SetData(log);
            slot.Show();
        }
    }

    public override void Hide()
    {
        m_LogPool.ReleaseAll();
        base.Hide();
    }
}
