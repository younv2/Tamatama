using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

/// <summary>
/// 던전 데이터를 관리하고 탐험 로직을 총괄하는 매니저
/// </summary>
public class DungeonManager : Singleton<DungeonManager>, IInitializable
{
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        // DataManager에서 GameData가 로드될 때까지 기다림
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);
        
        m_IsInit = true;
        CDLogger.Log("DungeonManager 초기화 완료", CDLogType.System);
        await UniTask.CompletedTask;
    }

    /// <summary>
    /// ID로 던전 데이터 찾기 (DataManager의 GameData에서 직접 참조)
    /// </summary>
    public DungeonSettingDataElement GetDungeonData(string _id)
    {
        var dic = DataManager.Instance.GameData.DungeonSettingData.DungeonDataDic;
        if (dic.TryGetValue(_id, out var data))
            return data;
        return null;
    }

    /// <summary>
    /// 모든 던전 목록 반환
    /// </summary>
    public List<DungeonSettingDataElement> GetAllDungeons()
    {
        return DataManager.Instance.GameData.DungeonSettingData.DungeonDatas;
    }
}
