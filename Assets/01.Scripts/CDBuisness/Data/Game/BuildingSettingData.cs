using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;
using UnityEngine;

[Serializable]
public class BuildingSettingData
{
    public List<BuildingSettingDataElement> BuildingDatas = new();
    
    // BuildingId -> Level -> Data
    [JsonIgnore] public Dictionary<string, Dictionary<int, BuildingSettingDataElement>> BuildingLevelDic = new();

    public void Init()
    {
        BuildingLevelDic.Clear();
        foreach (var data in BuildingDatas)
        {
            if (!BuildingLevelDic.ContainsKey(data.Id))
            {
                BuildingLevelDic.Add(data.Id, new Dictionary<int, BuildingSettingDataElement>());
            }
            BuildingLevelDic[data.Id][data.Level] = data;
        }
    }

    public BuildingSettingDataElement GetLevelData(string _id, int _level)
    {
        if (BuildingLevelDic.TryGetValue(_id, out var levels))
        {
            return levels.GetValueOrDefault(_level);
        }
        return null;
    }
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
