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
    public string IconImagePath; // [수정] SpriteName -> IconImagePath
    public long MaxStack;   // long으로 변경
    public float Weight;    // [추가] 아이템 개당 무게
    public long Price;     // [추가] 아이템 기본 가격

    // 명시적 속성 필드
    public ItemType Type;
    public ItemGrade Grade;
    public EquipmentType EquipType; // [추가] 장착 부위 타입
    public string TargetId; // 추가 (건물 ID 등 연관 데이터 연결용)
}
