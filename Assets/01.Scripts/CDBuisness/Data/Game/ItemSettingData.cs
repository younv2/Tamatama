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
    
    // 명시적 속성 필드 추가
    public ItemType Type;
    public ItemGrade Grade;
    public string TargetId; // 건물 ID 등 연관 데이터 연결용
}
