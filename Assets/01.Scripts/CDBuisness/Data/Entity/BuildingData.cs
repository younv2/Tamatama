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

    public void Upgrade()
    {
        m_SaveData.Level++;
        CDLogger.Log($"{Id} 건물 레벨업! (현재: {m_SaveData.Level})", CDLogType.Gameplay);
    }
}
