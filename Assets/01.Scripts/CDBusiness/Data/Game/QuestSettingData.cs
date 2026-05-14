using System;
using System.Collections.Generic;
using CD.Core;
using Newtonsoft.Json;

[Serializable]
public class QuestSettingData
{
    public List<QuestSettingDataElement> QuestDatas = new();
    [JsonIgnore] public Dictionary<string, QuestSettingDataElement> QuestDataDic = new();

    public void Init()
    {
        QuestDataDic.Clear();
        foreach (var quest in QuestDatas)
        {
            if (!QuestDataDic.ContainsKey(quest.Id))
                QuestDataDic.Add(quest.Id, quest);
        }
    }
}

[Serializable]
public class QuestSettingDataElement
{
    public string Id;
    public string PrevQuestId;
    public QuestType Type;
    public string TargetParam; // 건물 ID, 아이템 ID 등
    public int TargetValue;    // 목표 수량
    public string StartDialogId;
    public string EndDialogId;
    public List<string> GuidePath = new(); // [수정] string -> List<string> (Data Sync 호환)

    public Dictionary<string, long> Rewards = new(); // 아이템ID:수량
}
