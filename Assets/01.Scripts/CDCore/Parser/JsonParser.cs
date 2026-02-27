using Newtonsoft.Json;
using UnityEngine;

namespace CD.Core
{
    public static class JsonParser
    {
        public static T ParseJsonToObjectByPath<T>(string _path) where T: new()
        {
            var result = new T();
            string json = ParseToStringByPath(_path);
            if (string.IsNullOrEmpty(json)) 
                return result;

            try
            {
                var raw = JsonConvert.DeserializeObject<T>(json);

                if (raw != null)
                {
                    result = raw;
                }
            }
            catch (System.Exception e)
            {
                CDLogger.LogError($"파싱 실패: {e.Message}");
            }
            return result;
        }
        public static string ParseToStringByPath(string _path)
        {
            return ResourcesSystem.Instance.LoadResource<TextAsset>(_path).text;
        }

    }
}