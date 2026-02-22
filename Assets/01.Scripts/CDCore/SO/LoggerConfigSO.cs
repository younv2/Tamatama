/*
 LoggerConfigSO v0.1

기능 
    - Logger 컨피그 데이터
    - 로그를 키고 끌수 있는 세팅 데이터
 Todo
    -
 
 */
using System;
using UnityEngine;

namespace CD.Core
{
    [Serializable]
    public class LoggerConfig
    {
        public CDLogType LogType;
        public bool IsEnabled = true;
        public Color Color = Color.white;
    }

    [CreateAssetMenu(fileName = "LoggerConfig", menuName = "Config/LoggerConfig")]
    public class LoggerConfigSO : ScriptableObject
    {
        public bool MasterLogSwitch = true;
        public LoggerConfig[] LoggerConfigs;

        private void OnValidate()
        {
            if (LoggerConfigs == null) return;

            var duplicateCheck = new System.Collections.Generic.HashSet<CDLogType>();
            foreach (var config in LoggerConfigs)
            {
                if (config == null) continue;

                if (duplicateCheck.Contains(config.LogType))
                {
                    CDLogger.Log($"중복된 타입이 발견되었습니다: {config.LogType}",CDLogType.System);
                }
                else
                {
                    duplicateCheck.Add(config.LogType);
                }
            }
        }
    }

}


