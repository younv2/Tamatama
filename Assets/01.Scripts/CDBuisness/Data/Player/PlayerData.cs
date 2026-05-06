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
    [JsonProperty("Encyclopedia")] public EggEncyclopediaData EggEncyclopedia { get; private set; } = new();
    [JsonProperty("VillageLogs")] public List<VillageLogEntry> VillageLogs = new();
    
    [JsonProperty("ActiveQuestId")] public string ActiveQuestId;
    [JsonProperty("QuestProgress")] public int QuestProgress;
    [JsonProperty("CompletedQuestIds")] public List<string> CompletedQuestIds = new();

    [JsonProperty("IsNewUser")] public bool IsNewUser = true;

    [JsonProperty("Gold")] public long Gold;

    // --- [프로필 데이터] ---
    [JsonProperty("Nickname")] public string Nickname = "신입 영주";
    [JsonProperty("Title")] public string Title = "시작하는 자";
    [JsonProperty("Level")] public int Level = 1;
    [JsonProperty("Reputation")] public float Reputation = 0; // 영주 평판 (경험치 개념)
    [JsonProperty("RepTamaId")] public string RepresentativeTamaId; // 대표 타마의 Guid

    public void Init()
    {
        var config = DataManager.Instance.GameData.GlobalConfigSettingData;

        if (IsNewUser)
        {
            CDLogger.Log("신규 유저다! 초기 아이템을 지급하자.", CDLogType.System);
            GiveStarterItems();

            Gold = config.NewUserGoldAmount; // 초기 자금 연동

            IsNewUser = false;
            SaveManager.Instance.SaveData("PlayerData", this);
        }
        else
        {
            CDLogger.Log("기존 유저 환영합니다.", CDLogType.System);
        }

        HatchData.SetupData(config.MaxNestAmount, config.MaxHatchEggAmountInNest, config.BaseHatchEggAmountInNest);
        InventoryData.SetupData();

        CDLogger.Log("플레이어 데이터 초기화 완료", CDLogType.Gameplay);
    }

    public void AddGold(long _amount)
    {
        Gold += _amount;
        CDLogger.Log($"유저 골드 변경: +{_amount} (현재: {Gold})", CDLogType.System);
    }

    public bool UseGold(long _amount)
    {
        if (Gold < _amount)
        {
            CDLogger.Log($"유저 골드가 부족합니다! (필요: {_amount}, 보유: {Gold})", CDLogType.System);
            return false;
        }

        Gold -= _amount;
        CDLogger.Log($"유저 골드 사용: -{_amount} (현재: {Gold})", CDLogType.System);
        return true;
    }

    private void GiveStarterItems()
    {
        PlayerInventoryUtil.AddItem("human_egg_01", 3);
    }
}
