/*
    LocalizingSytem v0.1

    기능 
        - 순수 로직(System)과 Unity 진입점(Manager)을 분리해 테스트/확장이 용이하도록 개선.

    Todo
        - 구글 스프레드시트 및 JSON 연동 기능 추가.
*/
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    public static class LocalizingSystem
    {

        public static LocalizationLanguage ResolveLanguage(SystemLanguage deviceLang)
        {
            switch (deviceLang)
            {
                case SystemLanguage.Korean: 
                    return LocalizationLanguage.KO;
                case SystemLanguage.English:
                    return LocalizationLanguage.EN;
                default:
                    CDLogger.Log($"지원하지 않는 기기 언어({deviceLang})입니다. 기본 언어(EN)로 설정합니다.", CDLogType.System);
                    return LocalizationLanguage.EN;
            }
        }
        public static LocalizationLanguage GetDeviceLanguage()
        {
            SystemLanguage deviceLanguage = Application.systemLanguage;

            return ResolveLanguage(deviceLanguage);
        }
        public static Dictionary<string,Dictionary<string, string>> ParseLanguageJson(string json)
        {
            var result = new Dictionary<string, Dictionary<string, string>>();

            if (string.IsNullOrEmpty(json)) return result;

            try
            {
                var raw = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json);

                result = raw;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[LocalizingSystem] 파싱 실패: {e.Message}");
            }

            return result;
        }
    }
}
