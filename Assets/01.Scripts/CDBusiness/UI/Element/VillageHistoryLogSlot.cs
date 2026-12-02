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
            // LocalizingManager에서 키를 찾음
            string localizedFormat = LocalizingManager.Instance.GetText(LocalizationCategory.VillageHistory, _entry.LogKey);
            
            // 파라미터가 ID일 경우 이름을 찾아 변환 (폴리싱)
            string[] resolvedParams = new string[_entry.Params.Length];
            for (int i = 0; i < _entry.Params.Length; i++)
            {
                string p = _entry.Params[i];
                
                // 건물 이름인 경우
                if (p.Contains("_") && DataManager.Instance.GameData.BuildingSettingData.BuildingLevelDic.ContainsKey(p))
                {
                    resolvedParams[i] = LocalizingManager.Instance.GetText(LocalizationCategory.BuildingName, p);
                }
                // 던전 이름인 경우
                else if (p.StartsWith("dungeon_"))
                {
                    resolvedParams[i] = LocalizingManager.Instance.GetText(LocalizationCategory.DungeonName, p);
                }
                // 퀘스트 이름인 경우
                else if (p.StartsWith("Q_"))
                {
                    resolvedParams[i] = LocalizingManager.Instance.GetText(LocalizationCategory.QuestTitle, p);
                }
                else
                {
                    resolvedParams[i] = p;
                }
            }

            m_ContentText.text = string.Format(localizedFormat, resolvedParams);
        }
    }

    public override void UpdateUI() { }
}
