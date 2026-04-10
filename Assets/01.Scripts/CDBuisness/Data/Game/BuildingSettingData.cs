using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;
using UnityEngine;

public enum BuildingType
{
    None,
    Building,
    Decoration
}

public enum BuildingInteractionType
{
    None,
    Rest,   // 여관 (HP)
    Work,
    Play,   // 오락 (Stress)
    Eat     // 식당 (Energy)
}

[Serializable]
public class BuildingSettingData
{
    public List<BuildingSettingDataElement> BuildingDatas = new();
    public Dictionary<string, BuildingSettingDataElement> BuildingDataDic = new();
}

[Serializable]
public class BuildingSettingDataElement
{
    public string Id;
    public int Level = 1; // 업그레이드 대응을 위한 레벨 필드 추가
    public string Name;
    public string Desc;
    public BuildingType Type;             // Building, Decoration
    public string Size;                  // "2,2" 형태
    public bool IsWalkable;

    [JsonConverter(typeof(SingleOrArrayConverter<string>))]
    public List<string> CostTypes = new();

    [JsonConverter(typeof(SingleOrArrayConverter<int>))]
    public List<int> Costs = new();

    public string SpritePath; 
    public BuildingInteractionType InteractionType; 

    // 상호작용 효과 데이터
    public StatType EffectStat;
    public float EffectValue;

    // 이용료 데이터 추가
    public string UseCostType = "Gold";
    public int UseCostValue;

    public Vector2Int GetSize()
    {
        if (string.IsNullOrEmpty(Size)) return Vector2Int.one;
        try
        {
            string[] split = Size.Split(',');
            return new Vector2Int(int.Parse(split[0]), int.Parse(split[1]));
        }
        catch
        {
            return Vector2Int.one;
        }
    }
}
