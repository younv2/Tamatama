using System;
using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Newtonsoft.Json;
using Cysharp.Threading.Tasks;

[Serializable]
public class VillageLogEntry
{
    public long Timestamp;
    public string LogKey;        // 로컬라이징 키
    public string[] Params;     // 파라미터들 (타마 이름, 건물 이름 등)

    public VillageLogEntry() { }
    public VillageLogEntry(string _key, params string[] _params)
    {
        Timestamp = DateTime.UtcNow.Ticks;
        LogKey = _key;
        Params = _params;
    }
}

public class VillageHistoryManager : Singleton<VillageHistoryManager>, IInitializable
{
    private const int MAX_LOG_COUNT = 50;
    private List<VillageLogEntry> m_Logs;
    public List<VillageLogEntry> Logs => m_Logs;

    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);
        
        // PlayerData의 리스트를 직접 참조하여 동기화 및 유지
        m_Logs = DataManager.Instance.PlayerData.VillageLogs;
        
        m_IsInit = true;
        await UniTask.CompletedTask;
    }

    /// <summary>
    /// 새로운 중요한 마을 사건을 기록합니다.
    /// </summary>
    public void RecordEvent(string _logKey, params string[] _params)
    {
        if (m_Logs == null) return;

        var entry = new VillageLogEntry(_logKey, _params);
        m_Logs.Insert(0, entry); // 최신 것이 맨 위(0번 인덱스)

        // 최근 50개만 유지 (가장 오래된 마지막 항목들 삭제)
        if (m_Logs.Count > MAX_LOG_COUNT)
        {
            m_Logs.RemoveRange(MAX_LOG_COUNT, m_Logs.Count - MAX_LOG_COUNT);
        }

        CDLogger.Log($"[마을 역사 기록] {_logKey}", CDLogType.Gameplay);
    }
}
