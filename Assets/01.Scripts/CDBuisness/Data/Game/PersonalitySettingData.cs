// [2026-03-15] AI로 작성됨
using System;
using System.Collections.Generic;

[Serializable]
public class PersonalitySettingData
{
    public List<PersonalitySettingDataElement> PersonalityDatas = new();
    public Dictionary<string, PersonalitySettingDataElement> PersonalityDataDic = new();
}

[Serializable]
public class PersonalitySettingDataElement
{
    public string Id;           // Boldness, Efficiency, Aggression, Mindset
    public float MinValue;
    public float MaxValue;
    public float Weight;
}
