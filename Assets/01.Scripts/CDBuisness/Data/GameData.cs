using CD.Core;
using System.Collections.Generic;
using UnityEngine;

public class GameData
{
    private const string DataPath = "Data";

    private Dictionary<string, double> m_GlobalConfigData;
    public void Init()
    {
        InitLanguageData();
        InitGlobalConfigData();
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
        var parsedData = JsonParser.ParseJsonToObjectByPath<Dictionary<string, double>>(dataPath);

    }

}

