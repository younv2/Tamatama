/*
    TimeManager v0.1
    기능: 서버 시간 동기화 및 실시간 시간(RealTime) 제공
    Todo: 
*/

using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

#if USE_BACKEND
using BackEnd; 
#endif

namespace CD.Core
{
    public class TimeManager : Singleton<TimeManager>, IInitializable
    {
        private DateTime m_LastSyncBaseTime;
        private float m_LastSyncLocalTime;
        private bool m_IsInit = false;

        public bool IsInit => m_IsInit;

        public async UniTask InitAsync()
        {
            SyncTime();
            AutoSyncLoop().Forget();
            await UniTask.CompletedTask;
        }

        public void SyncTime()
        {
#if USE_BACKEND
            BackendReturnObject bro = Backend.Utils.GetServerTime();
            
            if (bro.IsSuccess())
            {
                string serverTimeStr = bro.GetReturnValuetoJSON()["utcTime"].ToString();
                SetBaseTime(DateTime.Parse(serverTimeStr));
                CDLogger.Log("[TimeManager] 뒤끝 서버 시간 동기화 완료!", CDLogType.System);
            }
            else
            {
                SetBaseTime(DateTime.UtcNow);
                CDLogger.LogWarning("[TimeManager] 뒤끝 통신 실패! 로컬 시간으로 대체합니다.", CDLogType.System);
            }
#else
            SetBaseTime(DateTime.UtcNow);
            CDLogger.Log("[TimeManager] 로컬 시간 동기화 (오프라인 모드)", CDLogType.System);
#endif
        }

        private void SetBaseTime(DateTime _baseTime)
        {
            m_LastSyncBaseTime = _baseTime;
            m_LastSyncLocalTime = Time.realtimeSinceStartup;
            m_IsInit = true;
        }

        public DateTime GetRealTime()
        {
            if (!m_IsInit) 
                return DateTime.UtcNow;

            float elapsedSeconds = Time.realtimeSinceStartup - m_LastSyncLocalTime;
            return m_LastSyncBaseTime.AddSeconds(elapsedSeconds);
        }

        private async UniTaskVoid AutoSyncLoop()
        {
            while (true)
            {
                await UniTask.Delay(TimeSpan.FromHours(1), ignoreTimeScale: true);
                SyncTime();
            }
        }
    }
}