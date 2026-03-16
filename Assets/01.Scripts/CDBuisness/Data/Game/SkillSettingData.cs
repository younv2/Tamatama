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
    public SkillType Type;
    public bool IsRandomGetWhenHatch; // 파싱 툴에서 자동 변환됨
}
