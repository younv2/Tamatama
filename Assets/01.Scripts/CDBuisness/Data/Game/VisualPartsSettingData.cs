using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;

[Serializable]
public class VisualPartsSettingData
{
    public List<VisualPartsSettingDataElement> PartsDatas = new();
    public Dictionary<VisualPartType, List<VisualPartsSettingDataElement>> PartsByCategoryDic = new();
}

[Serializable]
public class VisualPartsSettingDataElement
{
    public string Id;
    public VisualPartType Category;
    public StatGrade MinGrade;
    public StatGrade MaxGrade;

    [JsonConverter(typeof(SingleOrArrayConverter<RaceType>))]
    public List<RaceType> RaceLimit = new(); // 단일 "ALL" 문자열도 [RaceType.ALL] 리스트로 자동 변환됨
    
    public int Weight;

    public bool IsRaceAllowed(RaceType _raceType)
    {
        if (RaceLimit == null || RaceLimit.Count == 0) return true;
        return RaceLimit.Contains(RaceType.ALL) || RaceLimit.Contains(_raceType);
    }
}
