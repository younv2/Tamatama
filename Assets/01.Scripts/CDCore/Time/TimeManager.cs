/*
 
 
 */

using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using CD.Core;

#if USE_BACKEND
using BackEnd; 
#endif

public class TimeManager : Singleton<TimeManager>
{
    private DateTime m_LastSyncBaseTime;
    private float m_LastSyncLocalTime;
    private bool m_IsInitialized = false;

    public void Init()
    {
        SyncTime();
        AutoSyncLoop().Forget();
    }

    public void SyncTime()
    {
#if USE_BACKEND
        BackendReturnObject bro = Backend.Utils.GetServerTime();
        
        if (bro.IsSuccess())
        {
            string serverTimeStr = bro.GetReturnValuetoJSON()["utcTime"].ToString();
            SetBaseTime(DateTime.Parse(serverTimeStr));
            Debug.Log("[TimeManager] 뒤끝 서버 시간 동기화 완료!");
        }
        else
        {
            SetBaseTime(DateTime.UtcNow);
            Debug.LogWarning("[TimeManager] 뒤끝 통신 실패! 로컬 시간으로 대체합니다.");
        }
#else
        SetBaseTime(DateTime.UtcNow);
        CDLogger.Log("[TimeManager] 로컬 시간 동기화 (오프라인 모드)",CDLogType.System);
#endif
    }

    private void SetBaseTime(DateTime _baseTime)
    {
        m_LastSyncBaseTime = _baseTime;
        m_LastSyncLocalTime = Time.realtimeSinceStartup;
        m_IsInitialized = true;
    }

    public DateTime GetRealTime()
    {
        if (!m_IsInitialized) 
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