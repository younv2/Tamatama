using System;
using System.IO;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

namespace CD.Core
{
    public class SaveManager : Singleton<SaveManager>, IInitializable
    {
        public bool IsInit { get; private set; }

        private JsonSerializerSettings m_JsonSettings;

        public UniTask InitAsync()
        {
            m_JsonSettings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto,
                Formatting = Formatting.Indented,         // 다시 보기 좋게 들여쓰기 추가
                NullValueHandling = NullValueHandling.Ignore,
                DefaultValueHandling = DefaultValueHandling.Ignore // 0이나 기본값은 여전히 생략해서 용량 절약
            };

            IsInit = true;
            CDLogger.Log("SaveManager 초기화 완료", CDLogType.System);
            return UniTask.CompletedTask;
        }

        private string GetFilePath(string _fileName)
        {
            return $"{Application.persistentDataPath}/{_fileName}.json";
        }

        /// <summary>
        /// 어떤 객체(T)든 JSON으로 변환하여 로컬에 저장합니다.
        /// </summary>
        public void SaveData<T>(string _fileName, T _data)
        {
            if (_data == null)
            {
                CDLogger.LogError($"[SaveManager] 저장하려는 데이터({_fileName})가 Null입니다!");
                return;
            }

            try
            {
                string path = GetFilePath(_fileName);
                string jsonString = JsonConvert.SerializeObject(_data, m_JsonSettings);

                File.WriteAllText(path, jsonString);
                CDLogger.Log($"[SaveManager] {_fileName} 저장 완료!", CDLogType.System);
            }
            catch (Exception e)
            {
                CDLogger.LogError($"[SaveManager] {_fileName} 저장 실패: {e.Message}");
            }
        }

        /// <summary>
        /// 로컬의 JSON 파일을 읽어 지정한 객체(T)로 반환합니다.
        /// 파일이 없으면 새 인스턴스를 생성하여 반환합니다.
        /// </summary>
        public T LoadData<T>(string _fileName) where T : new()
        {
            string path = GetFilePath(_fileName);

            if (!File.Exists(path))
            {
                CDLogger.LogWarning($"[SaveManager] {_fileName} 세이브 파일이 없어 새로 생성합니다.");
                return new T();
            }

            try
            {
                string jsonString = File.ReadAllText(path);
                T data = JsonConvert.DeserializeObject<T>(jsonString, m_JsonSettings);

                return data != null ? data : new T();
            }
            catch (Exception e)
            {
                CDLogger.LogError($"[SaveManager] {_fileName} 로드 실패, 데이터가 초기화됩니다: {e.Message}");
                return new T();
            }
        }

        /// <summary>
        /// 특정 세이브 파일을 삭제합니다. (초기화 기능 등에 사용)
        /// </summary>
        public void DeleteData(string _fileName)
        {
            string path = GetFilePath(_fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
                CDLogger.Log($"[SaveManager] {_fileName} 삭제 완료.", CDLogType.System);
            }
        }
    }
}