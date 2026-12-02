using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using CD.Core;

[Serializable]
public class RuneSettingData
{
    public Dictionary<string, JToken> RuneConfig = new();
    public Dictionary<string, JToken> RuneSet = new();
    public Dictionary<string, JToken> RunePool = new();

    // 헬퍼 메서드: 특정 설정을 JObject로 가져오기
    public T GetConfig<T>(string _key) where T : class
    {
        if (RuneConfig.TryGetValue(_key, out var json))
        {
            return json.ToObject<T>();
        }
        return null;
    }

    public List<RuneUnlockStep> GetUnlockSteps()
    {
        if (RuneConfig.TryGetValue("RuneUnlockSteps", out var json))
        {
            if (json is JArray array) return array.ToObject<List<RuneUnlockStep>>();
            return new List<RuneUnlockStep> { json.ToObject<RuneUnlockStep>() };
        }
        return new List<RuneUnlockStep>();
    }

    /// <summary>
    /// 세트 효과 리스트 가져오기
    /// </summary>
    public List<RuneSetEffect> GetSetEffects(RuneSetType _type)
    {
        if (RuneSet.TryGetValue(_type.ToString(), out var json))
        {
            if (json is JArray array) return array.ToObject<List<RuneSetEffect>>();
            return new List<RuneSetEffect> { json.ToObject<RuneSetEffect>() };
        }
        return new List<RuneSetEffect>();
    }
}

[Serializable]
public class RuneUnlockStep
{
    public float Prob;
    public string CostId;
    public long Amount;
}

[Serializable]
public class RuneSetEffect
{
    public int Count;
    public StatType Stat;
    public float Value;
}
