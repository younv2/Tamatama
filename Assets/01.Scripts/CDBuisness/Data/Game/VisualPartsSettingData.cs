using System;
using System.Collections.Generic;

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
    public VisualPartType Category; // Enum으로 자동 매핑
    public StatGrade MinGrade;
    public StatGrade MaxGrade;
    public List<RaceType> RaceLimit = new();
    public int Weight;

    // 종족 제한 체크 도우미
    public bool IsRaceAllowed(RaceType _raceType)
    {
        if (RaceLimit == null || RaceLimit.Count == 0) return true;
        return RaceLimit.Contains(RaceType.ALL) || RaceLimit.Contains(_raceType);
    }
}
