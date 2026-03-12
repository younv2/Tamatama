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
    public string RaceId;       
    public double MinHatchTime; 
    public double MaxHatchTime; 
}
