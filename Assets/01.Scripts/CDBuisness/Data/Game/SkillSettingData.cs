using System;
using System.Collections.Generic;

[Serializable]
public class SkillSettingData
{
    public List<SkillSettingDataElement> SkillDatas = new();
    public Dictionary<string, SkillSettingDataElement> SkillDataDic = new();
}

[Serializable]
public class SkillSettingDataElement
{
    public string Id;
    public string Type;
    public string IsRandomGetWhenHatch; // JSON에서 "TRUE"/"FALSE"로 들어옴

    public bool IsRandomGet => IsRandomGetWhenHatch.ToUpper() == "TRUE";
}
