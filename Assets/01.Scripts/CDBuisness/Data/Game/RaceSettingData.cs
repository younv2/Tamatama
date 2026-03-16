using System;
using System.Collections.Generic;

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
    public string NameKey;      // 종족 이름 로컬라이징 키

    public float BaseSTR;
    public float BaseAGI;
    public float BaseINT;
    public float BaseLUK;
    public float BaseSTA;
    public float BaseEND;

    public string FixedSkill1;
    public string BaseBodyId;
    public List<VisualPartType> ReqParts = new(); // Enum 리스트로 자동 매핑

    public float GetBaseStat(StatType _type)
    {
        return _type switch
        {
            StatType.STR => BaseSTR,
            StatType.AGI => BaseAGI,
            StatType.INT => BaseINT,
            StatType.LUK => BaseLUK,
            StatType.STA => BaseSTA,
            StatType.END => BaseEND,
            _ => 0f
        };
    }
}
