using System;
using System.Collections.Generic;
using CD.Core;
using Newtonsoft.Json;
using System.Linq;

[Serializable]
public class DialogueSettingData
{
    public List<DialogueSettingDataElement> DialogueDatas = new();
    [JsonIgnore] public Dictionary<string, List<DialogueSettingDataElement>> DialogueGroupDic = new();

    public void Init()
    {
        DialogueGroupDic = DialogueDatas
            .OrderBy(d => d.Step)
            .GroupBy(d => d.GroupId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public List<DialogueSettingDataElement> GetDialogueGroup(string _groupId)
    {
        return DialogueGroupDic.GetValueOrDefault(_groupId);
    }
}

[Serializable]
public class DialogueSettingDataElement
{
    public string GroupId;
    public int Step;
    public string SpeakerName;
    public string PortraitPath;
    public string NextGroupId; // 선택지 확장을 위한 필드 (현재는 비워둠)
}
