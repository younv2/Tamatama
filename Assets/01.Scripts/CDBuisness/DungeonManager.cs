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

    public List<DungeonSettingDataElement> GetAllDungeons()
    {
        return DataManager.Instance.GameData.DungeonSettingData.DungeonDatas;
    }

    private Vector3 m_GatePosition = new Vector3(5, 5, 0); // 임시 게이트 좌표

    public async UniTask StartExpeditionAsync(DungeonSettingDataElement _data, List<TamaData> _party)
    {
        CDLogger.Log($"[연출] {_party.Count}명의 타마가 던전 게이트로 향합니다.", CDLogType.Gameplay);

        // 1. 실제 오브젝트들 찾기
        var tamaObjs = TamaManager.Instance.GetTamaObjects(_party);

        // 2. 게이트로 이동 (모두 도착할 때까지 대기)
        await TamaManager.Instance.MoveTamasToAsync(tamaObjs, m_GatePosition);

        // 3. 게이트 입장 (맵에서 사라짐)
        foreach (var t in tamaObjs) t.SetActive(false);

        // 4. 시뮬레이션 시작
        var simulator = new DungeonSimulator(_data, _party);
        simulator.StartSimulation();

        // [연출 대기] 시뮬레이션 끝난 후 잠깐 대기
        await UniTask.Delay(1000);

        // 5. 마을로 귀환 (0, 0 위치에서 다시 나타남)
        foreach (var t in tamaObjs)
        {
            t.transform.position = new Vector3(1,0);
            t.SetActive(true);
        }
        
        CDLogger.Log("[연출] 타마들이 마을로 무사히 귀환했습니다.", CDLogType.Gameplay);
    }
}
