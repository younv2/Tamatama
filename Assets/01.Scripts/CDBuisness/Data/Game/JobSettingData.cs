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
    
    [JsonConverter(typeof(FlexibleDictionaryConverter<string, float>))]
    public Dictionary<string, float> RequiredStats = new(); // &:& && 규칙
    
    [JsonConverter(typeof(FlexibleDictionaryConverter<string, float>))]
    public Dictionary<string, float> AptitudeWeights = new(); // &:& && 규칙
    
    [JsonConverter(typeof(FlexibleDictionaryConverter<string, float>))]
    public Dictionary<string, float> Bonuses = new(); // &:& && 규칙
    
    [JsonConverter(typeof(FlexibleDictionaryConverter<string, string>))]
    public Dictionary<string, string> VisualParts = new(); // &:& && 규칙 (카테고리:ID)
    
    [JsonConverter(typeof(FlexibleDictionaryConverter<StatType, float>))]
    public Dictionary<StatType, float> RuneStatWeights = new(); // ⭐ [추가] 룬 옵션 평가 가중치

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
