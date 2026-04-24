using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

[Serializable]
public class EggEncyclopediaData
{
    // 알 Id별 진행도 저장 (Key: EggId)
    [JsonProperty("EggProgress")]
    public Dictionary<string, EggProgressData> EggProgressDic = new();

    public EggProgressData GetProgress(string _eggId)
    {
        if (!EggProgressDic.ContainsKey(_eggId))
        {
            EggProgressDic[_eggId] = new EggProgressData { EggId = _eggId };
        }
        return EggProgressDic[_eggId];
    }
}

[Serializable]
public class EggProgressData
{
    public string EggId;
    
    // 이 알을 통해 발견한 파츠 ID 리스트 (중복 방지 HashSet)
    [JsonProperty("DiscoveredParts")]
    public HashSet<string> DiscoveredPartIds = new();

    // 현재 수집률 (0 ~ 100)
    [JsonProperty("DiscoveryPercent")]
    public float DiscoveryPercent = 0;

    [JsonIgnore] public bool IsUnlocked => DiscoveredPartIds.Count > 0 || DiscoveryPercent > 0;

    /// <summary>
    /// 새로운 파츠를 등록하고 수집률을 갱신합니다.
    /// </summary>
    public void RegisterParts(List<string> _partIds, int _totalPossibleCount)
    {
        bool changed = false;
        foreach (var id in _partIds)
        {
            if (string.IsNullOrEmpty(id)) continue;
            if (DiscoveredPartIds.Add(id)) changed = true;
        }

        if (changed && _totalPossibleCount > 0)
        {
            DiscoveryPercent = (DiscoveredPartIds.Count / (float)_totalPossibleCount) * 100f;
        }
    }
}
