using System;
using System.Collections.Generic;

[Serializable]
public class StatGradeSettingData
{
    public List<StatGradeSettingDataElement> GradeDatas = new();
    public Dictionary<string, StatGradeSettingDataElement> GradeDataDic = new();
}

[Serializable]
public class StatGradeSettingDataElement
{
    public string Grade;               // F ~ SSS
    public float InitialMultiplier;    // 초기 스탯 보정치
    public float GrowthPerLevel;      // 레벨당 성장량
    public float GradeFactor;         // 등급 확률 계수
}
