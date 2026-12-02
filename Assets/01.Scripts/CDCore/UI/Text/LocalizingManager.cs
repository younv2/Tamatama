/*
    LocalizingManager v0.2

    기능 
        - 순수 로직(System)과 Unity 진입점(Manager)을 분리해 테스트/확장이 용이하도록 개선.
*/
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CD.Core
{
    public class LocalizingData
    {
        public string Category;
        public string Key;
    }
    public class LocalizingManager : Singleton<LocalizingManager>
    {
        public event Action<LocalizationLanguage> OnLanguageChanged;

        public LocalizationLanguage CurLanguage { get; private set; } = LocalizationLanguage.KO;

        private Dictionary<LocalizationLanguage, Dictionary<string,Dictionary<string, string>>> languageTables =new();
        private Dictionary<string,Dictionary<string, string>> curLanguageTable = new();


        public void Initialize(LocalizationLanguage lang, Dictionary<string,Dictionary<string, string>> loadedTable)
        {
            if (!languageTables.ContainsKey(lang))
            {
                if (loadedTable != null)
                {
                    languageTables[lang] = loadedTable;
                    CDLogger.Log($"새로운 언어 데이터 캐싱 완료: {lang}", CDLogType.System);
                }
                else
                {
                    CDLogger.Log($"언어 데이터가 없습니다! 로드가 필요합니다: {lang}", CDLogType.System);
                    return;
                }
            }
            else
            {
                CDLogger.Log($"이미 로드된 언어입니다. 캐시된 데이터를 사용합니다: {lang}", CDLogType.System);
            }

            CurLanguage = lang;
            curLanguageTable = languageTables[lang];

            CDLogger.Log($"초기화 완료: {lang} ({curLanguageTable.Count} keys)",CDLogType.System);

            OnLanguageChanged?.Invoke(CurLanguage);
        }

        public void SetLanguage(LocalizationLanguage lang)
        {
            if (lang == CurLanguage)
                return;

            if (languageTables == null || !languageTables.ContainsKey(lang))
            {
                CDLogger.LogWarning($"{lang} 테이블이 없습니다.");
                return;
            }

            ApplyLanguageInternal(lang);
            OnLanguageChanged?.Invoke(CurLanguage);
        }

        public string GetText(LocalizationCategory _category, string _key, params object[] _params)
        {
            return GetText(_category.ToString(), _key, _params);
        }

        public string GetText(string _category, string _key, params object[] _params)
        {
            string resultText = $"[{_category}::{_key}]";

            if (curLanguageTable != null && curLanguageTable.TryGetValue(_category, out var categoryDict) &&
                categoryDict.TryGetValue(_key, out var value))
            {
                resultText = value;
            }

            if (_params != null && _params.Length > 0)
                resultText = string.Format(resultText, _params);

            return resultText;
        }

        private void ApplyLanguageInternal(LocalizationLanguage _lang)
        {
            CurLanguage = _lang;
            curLanguageTable = languageTables[_lang];
            CDLogger.Log($"[Localization] Language Applied: {CurLanguage}",CDLogType.System);
        }
        //TODO : 폰트 캐시 처리 필요 및 어드레서블 고려
        public TMP_FontAsset GetFontByLanguage(LocalizationLanguage _curLang)
        {
            switch(_curLang)
            {
                case LocalizationLanguage.KO:
                    return Resources.Load<TMP_FontAsset>("Fonts/NotoSansKR-Medium SDF");
                case LocalizationLanguage.EN:
                default:
                    return Resources.Load<TMP_FontAsset>("Fonts/Roboto-Medium SDF");
            }
        }
    }
}
