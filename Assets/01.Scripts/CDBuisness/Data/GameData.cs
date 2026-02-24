using CD.Core;
using UnityEngine;

public class GameData
{
    private const string DataPath = "Data";
    public void Init()
    {
        InitLanguageData();
    }

    private void InitLanguageData()
    {
        var curLang = LocalizingSystem.GetDeviceLanguage();
        string dataPath = $"{DataPath}/Language/Language_{curLang}.json";
        string jsonData = ResourcesSystem.Instance.LoadResource<TextAsset>(dataPath).text;
        var parsedData = LocalizingSystem.ParseLanguageJson(jsonData);
        LocalizingManager.Instance.Initialize(curLang, parsedData);
    }
}

