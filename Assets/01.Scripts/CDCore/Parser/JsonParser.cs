using Newtonsoft.Json;
using UnityEngine;

namespace CD.Core
{
    public static class JsonParser
    {
        public static T ParseJsonToObjectByPath<T>(string _path) where T: new()
        {
            string json = ParseToStringByPath(_path);
            if (string.IsNullOrEmpty(json)) 
                return new T();

            try
            {
                var raw = JsonConvert.DeserializeObject<T>(json);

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
            return ResourcesSystem.Instance.LoadResource<TextAsset>(_path).text;
        }

    }
}
