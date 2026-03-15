using System;
using System.Collections.Generic;

[Serializable]
public class RaceSettingData
{
    public List<RaceSettingDataElement> RaceDatas = new();
    public Dictionary<string, RaceSettingDataElement> RaceDataDic = new();
}

[Serializable]
public class RaceSettingDataElement
{
    public string Id;           // 예: Race_Human, Race_Demon
    public string NameKey;      // 종족 이름 로컬라이징 키

    public float BaseSTR;
    public float BaseAGI;
    public float BaseINT;
    public float BaseLUK;
    public float BaseSTA;
    public float BaseEND;

    public string FixedSkill1;
    public string BaseBodyId;
}
