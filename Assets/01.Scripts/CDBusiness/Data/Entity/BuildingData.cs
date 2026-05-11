using System;
using CD.Core;

/// <summary>
/// 개별 건물 인스턴스의 유동적인 데이터 (레벨, 경험치 등)
/// </summary>
[Serializable]
public class BuildingData
{
    private BuildingSaveData m_SaveData;
    private BuildingSettingDataElement m_SettingData;

    public string Id => m_SaveData.BuildingId;
    public int Level => m_SaveData.Level;
    public BuildingSettingDataElement SettingData => m_SettingData;

    public BuildingData(BuildingSaveData _saveData, BuildingSettingDataElement _settingData)
    {
        m_SaveData = _saveData;
        m_SettingData = _settingData;
    }

    public void RefreshSettingData()
    {
        var newData = DataManager.Instance.GameData.BuildingSettingData.GetLevelData(Id, Level);
        if (newData != null)
        {
            m_SettingData = newData;
        }
    }

    public bool CanUpgrade(out BuildingSettingDataElement _nextLevelData)
    {
        _nextLevelData = DataManager.Instance.GameData.BuildingSettingData.GetLevelData(Id, Level + 1);
        if (_nextLevelData == null) return false; // 다음 레벨 데이터 없음 (만렙)

        // 비용 체크
        foreach (var cost in _nextLevelData.BuildCost)
        {
            if (cost.Key.ToLower() == GlobalData.ID.Gold)
            {
                if (DataManager.Instance.PlayerData.Gold < cost.Value) return false;
            }
            else
            {
                if (PlayerInventoryUtil.GetItemCount(cost.Key) < cost.Value) return false;
            }
        }

        return true;
    }

    public bool TryUpgrade()
    {
        if (!CanUpgrade(out var nextData)) return false;

        // 비용 지불
        foreach (var cost in nextData.BuildCost)
        {
            if (cost.Key.ToLower() == GlobalData.ID.Gold) DataManager.Instance.PlayerData.UseGold((long)cost.Value);
            else PlayerInventoryUtil.RemoveItem(cost.Key, (int)cost.Value);
        }

        m_SaveData.Level++;
        m_SettingData = nextData;

        CDLogger.Log($"{Id} 건물 레벨업! (Lv.{Level - 1} -> Lv.{Level})", CDLogType.Gameplay);
        
        // [추가] 마을 역사 기록
        VillageHistoryManager.Instance.RecordEvent("VillageHistory_BuildingUpgraded", Id, Level.ToString());

        // 데이터 저장
        DataManager.Instance.SaveData();
        return true;
    }
}
