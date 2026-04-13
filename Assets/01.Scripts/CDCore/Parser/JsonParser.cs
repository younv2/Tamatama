using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace CD.Core
{
    public static class JsonParser
    {
        private static readonly JsonSerializerSettings m_DefaultSettings = new JsonSerializerSettings
        {
            Converters = new List<JsonConverter> { new UniversalSingleOrArrayConverter() }
        };

        public static T ParseJsonToObjectByPath<T>(string _path) where T: new()
        {
            string json = ParseToStringByPath(_path);
            if (string.IsNullOrEmpty(json))
            {
                CDLogger.LogWarning($"파싱 데이터가 비어있습니다 확인이 필요합니다. [Path = {_path}]");
                return new T();
            }
            try
            {
                var raw = JsonConvert.DeserializeObject<T>(json, m_DefaultSettings);

                if (raw != null)
                {
                    return raw;
                }
            }
            catch (System.Exception e)
            {
                CDLogger.LogError($"파싱 실패: {e.Message}");
            }
            return new T();
        }

        public static async UniTask<T> ParseJsonToObjectByPathAsync<T>(string _path) where T : new()
        {
            string json = await ParseToStringByPathAsync(_path);
            if (string.IsNullOrEmpty(json))
            {
                CDLogger.LogWarning($"파싱 데이터가 비어있습니다 확인이 필요합니다. [Path = {_path}]");
                return new T();
            }
            try
            {
                var raw = JsonConvert.DeserializeObject<T>(json, m_DefaultSettings);

                if (raw != null)
                {
                    return raw;
                }
            }
            catch (System.Exception e)
            {
                CDLogger.LogError($"파싱 실패: {e.Message}");
            }
            return new T();
        }

        public static string ParseToStringByPath(string _path)
        {
            return ResourcesSystem.Instance.LoadResource<TextAsset>(_path)?.text;
        }

        public static async UniTask<string> ParseToStringByPathAsync(string _path)
        {
            var textAsset = await ResourcesSystem.Instance.LoadResourceAsync<TextAsset>(_path);
            return textAsset?.text;
        }

    }
}
