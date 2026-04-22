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
    Eat,     // 식당 (Energy)
    Market  // 시장 (아이템 매매)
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
    public int Level = 1; 
    public BuildingType Type;             
    public string Size;                  // "2,2" 형태
    public bool IsWalkable;

    public Dictionary<string, float> BuildCost = new(); 
    public Dictionary<string, float> UsageCost = new(); 

    public string SpritePath; 
    public BuildingInteractionType InteractionType; 
    public Dictionary<string, float> InteractionEffects = new(); 

    public Vector2Int GetSize()
    {
        if (string.IsNullOrEmpty(Size)) return Vector2Int.one;
        try
        {
            string[] split = Size.Split(',');
            if (split.Length >= 2)
            {
                return new Vector2Int(int.Parse(split[0]), int.Parse(split[1]));
            }
            return Vector2Int.one;
        }
        catch
        {
            return Vector2Int.one;
        }
    }
}
