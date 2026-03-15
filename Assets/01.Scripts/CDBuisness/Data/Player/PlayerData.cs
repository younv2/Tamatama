// [2026-03-15] AI로 작성됨
using CD.Core;
using System;
using System.Collections.Generic;

[Serializable]
public class PlayerData
{
    public List<CharacterData> Characters = new();
    public HatchData HatchData { get; private set; } = new();
    public InventoryData InventoryData { get; private set; } = new();

    public bool IsNewUser = true;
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
        PlayerInventoryUtil.AddItem("Egg_Normal_Human_1", 3);
    }

}
