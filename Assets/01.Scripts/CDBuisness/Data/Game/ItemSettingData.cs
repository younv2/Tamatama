using System;
using System.Collections.Generic;

[Serializable]
public class ItemSettingData
{
    public List<ItemSettingDataElement> ItemDatas = new();
    public Dictionary<string, ItemSettingDataElement> ItemDataDic = new();
}

[Serializable]
public class ItemSettingDataElement
{
    public string Id;
    public string SpriteName;
    public int MaxStack;
}
