using CD.Core;
using UnityEngine;
using System;

public class VillageHistoryLogSlot : BaseSlot
{
    [SerializeField] private TextUI m_TimeText;
    [SerializeField] private TextUI m_ContentText;

    public override void OnInit()
    {
    }

    public void SetData(VillageLogEntry _entry)
    {
        if (_entry == null) return;

        // 1. 시간 표시 (예: "14:25")
        DateTime dt = new DateTime(_entry.Timestamp);
        if (m_TimeText != null) m_TimeText.text = dt.ToLocalTime().ToString("HH:mm");

        // 2. 내용 로컬라이징 및 파라미터 적용
        if (m_ContentText != null)
        {
            // LocalizingManager에서 키를 찾고 파라미터를 채워넣음
            // 예: "VillageHistory_DungeonClear" -> "{0} 던전을 클리어했습니다!"
            string localizedFormat = LocalizingManager.Instance.GetText("VillageHistory", _entry.LogKey);
            m_ContentText.text = string.Format(localizedFormat, _entry.Params);
        }
    }

    public override void UpdateUI() { }
}
