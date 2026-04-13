using System;
using System.Collections.Generic;
using CD.Core;

[Serializable]
public class JobSettingData
{
    public List<JobSettingDataElement> JobDatas = new();
    public Dictionary<string, JobSettingDataElement> JobDataDic = new();
}

[Serializable]
public class JobSettingDataElement
{
    public string Id;
    
    public Dictionary<string, float> RequiredStats = new(); // &:& && 규칙
    public Dictionary<string, float> AptitudeWeights = new(); // &:& && 규칙
    public Dictionary<string, float> Bonuses = new(); // &:& && 규칙
    public Dictionary<string, string> VisualParts = new(); // &:& && 규칙 (카테고리:ID)

    public float InstinctValue; // 단일 수치

    public float GetBonus(string _bonusKey)
    {
        if (Bonuses.TryGetValue(_bonusKey, out float val)) return val;
        return 0f;
    }

    public string GetVisualPart(string _category)
    {
        if (VisualParts.TryGetValue(_category, out string partId)) return partId;
        return string.Empty;
    }
}
