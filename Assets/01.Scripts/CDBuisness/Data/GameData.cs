using CD.Core;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class GameData
{
    private const string DataPath = "Data";

    public GlobalConfigData GlobalConfigData;
    public void Init()
    {
        InitLanguageData();
        InitGlobalConfigData();

        CDLogger.Log("게임 데이터 초기화 완료", CDLogType.System);
    }

    private void InitLanguageData()
    {
        var curLang = LocalizingSystem.GetDeviceLanguage();
        string dataPath = $"{DataPath}/Language/Language_{curLang}.json";
        var parsedData = JsonParser.ParseJsonToObjectByPath<Dictionary<string,Dictionary<string,string>>>(dataPath);
        LocalizingManager.Instance.Initialize(curLang, parsedData);
    }
    private void InitGlobalConfigData()
    {
        string dataPath = $"{DataPath}/GlobalConfig.json";
        GlobalConfigData = JsonParser.ParseJsonToObjectByPath<GlobalConfigData>(dataPath);
    }

}

