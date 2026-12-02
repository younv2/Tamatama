using System;
using System.Collections.Generic;
using CD.Core;
using Newtonsoft.Json;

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
    
    public Dictionary<string, float> Bonuses = new(); // &:& && 규칙
    
    public Dictionary<string, string> VisualParts = new(); // &:& && 규칙 (카테고리:ID)
    
    public Dictionary<StatType, float> RuneStatWeights = new(); // &:& && 규칙 (StatType:가중치)

    public string IconImage; // [신규] 아이콘 이미지 경로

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
