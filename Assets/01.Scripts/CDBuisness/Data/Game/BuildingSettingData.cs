using System;
using System.Collections.Generic;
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
    Rest,
    Work,
    Play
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
    public string Name;
    public string Desc;
    public BuildingType Type;             // Building, Decoration
    public string Size;                  // "2,2" 형태
    public bool IsWalkable;
    
    public List<string> CostTypes = new();
    public List<int> Costs = new();

    public string PrefabId;
    public BuildingInteractionType InteractionType; // None, Rest, Work, Play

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
