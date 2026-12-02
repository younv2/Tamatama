using System;
using System.Collections.Generic;

[Serializable]
public class EggSettingData
{
    public List<EggSettingDataElement> EggDatas = new();
    public Dictionary<string, EggSettingDataElement> EggDataDic = new();
}

[Serializable]
public class EggSettingDataElement
{
    public string Id;           
    public RaceType RaceId;       
    public double MinHatchTime; 
    public double MaxHatchTime; 
    public string VisualPool;
    public string CollectionGroupId; // 추가: 도감 성장 템플릿 ID
}
