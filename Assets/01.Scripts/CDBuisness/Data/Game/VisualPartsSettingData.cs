using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;

[Serializable]
public class VisualPartsSettingData
{
    public List<VisualPartsSettingDataElement> PartsDatas = new();
    
    // Category -> List<Elements>
    public Dictionary<VisualPartType, List<VisualPartsSettingDataElement>> PartsByCategoryDic = new();

    public void Init()
    {
        // 로직 필요 시 추가
    }
}

[Serializable]
public class VisualPartsSettingDataElement
{
    public string Id;
    public VisualPartType Category;
    public StatGrade MinGrade;
    public StatGrade MaxGrade;

    [JsonConverter(typeof(SingleOrArrayConverter<RaceType>))]
    public List<RaceType> RaceLimit = new(); 
    
    public int Weight;
    public string VisualPool; 

    public bool IsRaceAllowed(RaceType _raceType)
    {
        if (RaceLimit == null || RaceLimit.Count == 0) return true;
        return RaceLimit.Contains(RaceType.ALL) || RaceLimit.Contains(_raceType);
    }

    public bool IsInPool(string _targetPool)
    {
        if (string.IsNullOrEmpty(VisualPool)) return true; 
        if (string.IsNullOrEmpty(_targetPool)) return true;

        string[] pools = VisualPool.Split(',');
        foreach (var p in pools)
        {
            if (p.Trim().Equals(_targetPool, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }
}
