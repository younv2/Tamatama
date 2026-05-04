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
            // JArray인지 확인 후 변환
            if (json is JArray array) return array.ToObject<List<RuneUnlockStep>>();
            // 단일 객체인 경우 리스트로 감싸서 반환
            return new List<RuneUnlockStep> { json.ToObject<RuneUnlockStep>() };
        }
        return new List<RuneUnlockStep>();
    }
}

[Serializable]
public class RuneUnlockStep
{
    public float Prob;
    public string CostId;
    public long Amount;
}
