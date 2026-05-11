using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;

[Serializable]
public class RaceSettingData
{
    public List<RaceSettingDataElement> RaceDatas = new();
    public Dictionary<RaceType, RaceSettingDataElement> RaceDataDic = new();
}

[Serializable]
public class RaceSettingDataElement
{
    public RaceType Id;           // Enum으로 자동 매핑
    
    public Dictionary<string, float> BaseStats = new(); // &:& && 규칙으로 들어온 딕셔너리

    public string FixedSkill1;
    public string BaseBodyId;

    public List<string> ReqParts = new(); // && 규칙으로 들어온 리스트

    public float GetBaseStat(string _statName)
    {
        if (BaseStats.TryGetValue(_statName, out float val)) return val;
        return 0f;
    }

    public float GetBaseStat(StatType _type) => GetBaseStat(_type.ToString());
}
