// [2026-03-15] AI로 작성됨
using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

[Serializable]
public class BuildingSaveData
{
    [JsonProperty("BuildingId")] public string BuildingId;
    [JsonProperty("X")] public int X;
    [JsonProperty("Y")] public int Y;
    [JsonProperty("Level")] public int Level = 1;

    [JsonIgnore] public Vector2Int Origin
    {
        get => new Vector2Int(X, Y);
        set
        {
            X = value.x;
            Y = value.y;
        }
    }
}

[Serializable]
public class PlayerData
{
    [JsonProperty("Characters")] public List<TamaData> Characters = new();
    [JsonProperty("Buildings")] public List<BuildingSaveData> PlacedBuildings = new(); 
    [JsonProperty("Hatch")] public HatchData HatchData { get; private set; } = new();
    [JsonProperty("Inventory")] public InventoryData InventoryData { get; private set; } = new();

    [JsonProperty("IsNewUser")] public bool IsNewUser = true;
    public void Init()
    {
        if (IsNewUser)
        {
            CDLogger.Log("신규 유저다! 초기 아이템을 지급하자.", CDLogType.System);
            GiveStarterItems();

            IsNewUser = false;

            SaveManager.Instance.SaveData("PlayerData", this);
        }
        else
        {
            CDLogger.Log("기존 유저 환영합니다.", CDLogType.System);
        }

        var config = DataManager.Instance.GameData.GlobalConfigSettingData;
        HatchData.SetupData(config.MaxNestAmount, config.MaxHatchEggAmountInNest, config.BaseHatchEggAmountInNest);
        InventoryData.SetupData();


        CDLogger.Log("플레이어 데이터 초기화 완료", CDLogType.Gameplay);
    }
    private void GiveStarterItems()
    {
        PlayerInventoryUtil.AddItem("human_egg_01", 3);
    }

}
