using System;
using System.Collections.Generic;
using UnityEngine;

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
    public string Type;             // Building, Decoration
    public string Size;             // "2,2" 형태의 문자열
    public bool IsWalkable;
    
    // 리스트 필드 (시트에서 &&를 사용하면 배열로 자동 변환됨)
    public List<string> CostTypes = new();
    public List<int> Costs = new();

    public string PrefabId;         // Addressables ID
    public string InteractionType;  // None, Rest, Work, Play 등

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
