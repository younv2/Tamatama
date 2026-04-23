/*
 LoggerConfigSO v0.1

기능 
    - 커스텀 로그
 Todo
    -
 
 */

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CD.Core
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }
    public enum CDLogType
    {
        System,
        Gameplay,
        UI,
        Network,
        Audio,
        Performance,
        Custom
    }
    public static class CDLogger
    {
        private static LoggerConfigSO m_Config;
        private static Dictionary<CDLogType, string> m_LogColorDict = new Dictionary<CDLogType, string>();
        private static Dictionary<CDLogType, bool> m_LogEnabledDict = new Dictionary<CDLogType, bool>();

        private static void CheckConfig()
        {
            if (m_Config != null) return;

            m_Config = UnityEngine.Resources.Load<LoggerConfigSO>("LoggerConfig");

            if (m_Config != null)
            {
                foreach(var data in m_Config.LoggerConfigs)
                {
                    m_LogColorDict[data.LogType] = ColorUtility.ToHtmlStringRGB(data.Color);
                    m_LogEnabledDict[data.LogType] = data.IsEnabled;
                }
            }
        }

        public static bool Assert(bool _condition, string _message, CDLogType _type = CDLogType.System)
        {
            if (!_condition)
            {
                LogError($"[Assert Failed] {_message}", _type);
                return false; 
            }
            return true; 
        }
        public static bool IsNull<T>(T _target, string _message = "", CDLogType _type = CDLogType.System) where T : class
        {
            // 유니티 오브젝트의 경우 '가짜 Null' 체크를 위해 별도 처리 필요
            if (_target is UnityEngine.Object unityObj)
            {
                if (unityObj == null)
                {
                    string msg = string.IsNullOrEmpty(_message) ? $"{typeof(T).Name} is Unity-Null!" : _message;
                    LogError($"[Null Check] {msg}", _type);
                    return true;
                }
                return false;
            }

            // 일반 C# 객체 체크
            if (_target == null)
            {
                string msg = string.IsNullOrEmpty(_message) ? $"{typeof(T).Name} is Null!" : _message;
                LogError($"[Null Check] {msg}", _type);
                return true;
            }
            return false;
        }
        [Conditional("ENABLE_LOG")]
        public static void Log(string _message, CDLogType _logType = CDLogType.Custom,
            [CallerFilePath] string _path = "", [CallerMemberName] string _mem = "")
        {
            DoLog(LogLevel.Info, _logType, _message, _path, _mem);
        }

        [Conditional("ENABLE_LOG")]
        public static void LogWarning(string _message, CDLogType _logType = CDLogType.System,
            [CallerFilePath] string _path = "", [CallerMemberName] string _mem = "")
        {
            DoLog(LogLevel.Warning, _logType, _message, _path, _mem);
        }

        [Conditional("ENABLE_LOG")]
        public static void LogError(string _message, CDLogType _logType = CDLogType.System,
            [CallerFilePath] string _path = "", [CallerMemberName] string _mem = "")
        {
            DoLog(LogLevel.Error, _logType, _message, _path, _mem);
        }

        /// <summary>
        /// 표현되는 방식 - _logType에 따라 보여줌. 예시) [System] [SystemManager::SystemInit] System initialized successfully.
        /// </summary>
        /// <param name="_message"></param>
        /// <param name="_logLevel"></param>
        /// <param name="_logType"></param>
        /// <param name="_filePath"></param>
        /// <param name="_memberName"></param>
        [Conditional("ENABLE_LOG")]
        private static void DoLog(LogLevel _logLevel = LogLevel.Info, CDLogType _logType = CDLogType.Custom, string _message = "",
            string _filePath = "", string _memberName = "")
        {
            if (!GetIsEnabled(_logType)) return;
            string className = System.IO.Path.GetFileNameWithoutExtension(_filePath);

            string logHeader = $"<b>[{_logType}] [{className}::{_memberName}]</b>";
            string logMessage = $"{logHeader} {_message}";

            switch (_logLevel)
            {
                case LogLevel.Info:
                    UnityEngine.Debug.Log($"<color={GetColorCode(_logType)}>{logMessage}</color>");
                    break;
                case LogLevel.Warning:
                    UnityEngine.Debug.LogWarning($"<color=#eeee00>{logMessage}</color>");
                    break;
                case LogLevel.Error:
                    UnityEngine.Debug.LogError($"<color=#ff0000>{logMessage}</color>");
                    break;
            }
        }

        private static bool GetIsEnabled(CDLogType _logType)
        {
            CheckConfig();
            return m_LogEnabledDict.TryGetValue(_logType, out bool isEnabled) ? isEnabled : true;
        }
        public static string GetColorCode(CDLogType _logType)
        {
            CheckConfig();
            return m_LogColorDict.TryGetValue(_logType, out string colorCode) ? "#" + colorCode : "#FFFFFF";
        }
    }
}
