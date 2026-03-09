using CD.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class GameData
{
    private const string DataPath = "Data";

    public GlobalConfigSettingData GlobalConfigSettingData = new();
    public ItemSettingData ItemSettingData = new();
    public void Init()
    {
        InitLanguageData();
        InitGlobalConfigSettingData();
        InitItemData();

        CDLogger.Log("게임 데이터 초기화 완료", CDLogType.System);
    }

    private void InitLanguageData()
    {
        var curLang = LocalizingSystem.GetDeviceLanguage();
        string dataPath = $"{DataPath}/Language/Language_{curLang}.json";
        var parsedData = JsonParser.ParseJsonToObjectByPath<Dictionary<string,Dictionary<string,string>>>(dataPath);
        LocalizingManager.Instance.Initialize(curLang, parsedData);
    }
    private void InitGlobalConfigSettingData()
    {
        string dataPath = $"{DataPath}/GlobalConfig.json";
        GlobalConfigSettingData = JsonParser.ParseJsonToObjectByPath<GlobalConfigSettingData>(dataPath);
    }
    private void InitItemData()
    {
        string dataPath = $"{DataPath}/Item.json";
        ItemSettingData.ItemDatas = JsonParser.ParseJsonToObjectByPath<List<ItemSettingDataElement>>(dataPath);
        foreach(var data in ItemSettingData.ItemDatas)
        {
            ItemSettingData.ItemDataDic.Add(data.Id, data);
        }
    }

}

