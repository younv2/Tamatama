using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// 룬 아이템 데이터
/// </summary>
[Serializable]
public class RuneInventoryItemData : BaseInventoryItemData
{
    [JsonProperty("Type")] public override string ItemType => "Rune";

    [JsonProperty("Shape")] public RuneShape Shape;
    [JsonProperty("SetType")] public RuneSetType SetType;
    [JsonProperty("Level")] public int Level;

    // 부옵션 리스트 (최대 4 + 보너스 2 = 6개)
    [JsonProperty("SubStats")] public List<StatModifier> SubStats = new();

    // 대장장이 강화 관련 필드
    [JsonProperty("UnlockedBonusSlots")] public int UnlockedBonusSlots = 0; // 추가로 연 슬롯 수 (0~2)
    [JsonProperty("IsLocked")] public bool IsLocked = false;               // 실패하여 강화 동결 여부

    [JsonIgnore] public bool IsSetRune => SetType != RuneSetType.None;
    [JsonIgnore] public int TotalSubStatCapacity => 4 + UnlockedBonusSlots;
}

[Serializable]
public struct StatModifier
{
    public StatType StatType;
    public float Value;
    public bool IsPercent; // 수치인지 퍼센트인지
}
