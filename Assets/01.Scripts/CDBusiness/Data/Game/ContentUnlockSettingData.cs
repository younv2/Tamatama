using System;
using System.Collections.Generic;
using CD.Core;
using Newtonsoft.Json;

[Serializable]
public class ContentUnlockSettingData
{
    public List<ContentUnlockSettingDataElement> ContentUnlockDatas = new();
    [JsonIgnore] public Dictionary<string, ContentUnlockSettingDataElement> ContentUnlockDataDic = new();

    public void Init()
    {
        ContentUnlockDataDic.Clear();
        foreach (var data in ContentUnlockDatas)
        {
            if (!ContentUnlockDataDic.ContainsKey(data.Id))
                ContentUnlockDataDic.Add(data.Id, data);
        }
    }
}

[Serializable]
public class ContentUnlockSettingDataElement
{
    public string Id;            // GNB_Shop, HUD_Dungeon 등
    public string RequiredQuestId; // 해금에 필요한 퀘스트 ID
    public string Description;     // 개발용 설명
}
