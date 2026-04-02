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

    private Vector3 m_GatePosition = new Vector3(5, 3, 0); // 임시 게이트 좌표

    public async UniTask StartExpeditionAsync(DungeonSettingDataElement _data, List<TamaData> _party)
    {
        // [중요] 목적지를 그리드 중심점으로 강제 보정 (Pathfinder 인식률 100% 보장)
        Vector2Int gateCell = GridManager.Instance.WorldToCell(m_GatePosition);
        Vector3 snappedGatePos = GridManager.Instance.CellToWorld(gateCell);
        
        CDLogger.Log($"[DungeonManager] {_party.Count}명의 타마 파견 시작. 목적지(보정): {snappedGatePos}", CDLogType.Gameplay);

        var tamaObjs = TamaManager.Instance.GetTamaObjects(_party);
        if (tamaObjs.Count == 0) return;

        // 1. 각 타마가 개별적으로 게이트에 도착하면 사라지게 함
        List<UniTask> individualMoveTasks = new List<UniTask>();
        foreach (var tama in tamaObjs)
        {
            individualMoveTasks.Add(MoveAndDisableIndividual(tama, snappedGatePos));
        }

        // 2. 모든 타마가 각자 게이트에 들어가서 비활성화될 때까지 대기
        await UniTask.WhenAll(individualMoveTasks);

        CDLogger.Log("[DungeonManager] 모든 대원이 입장을 마쳤습니다.", CDLogType.Gameplay);

        // 3. 시뮬레이션 시작
        var simulator = new DungeonSimulator(_data, _party);
        simulator.StartSimulation();

        await UniTask.Delay(2000);

        // 4. 마을로 귀환 (0, 0 위치에서 다시 활성화)
        foreach (var t in tamaObjs)
        {
            t.transform.position = Vector3.zero;
            t.SetActive(true);
        }
        
        CDLogger.Log("[DungeonManager] 탐험 종료. 대원들이 광장으로 돌아왔습니다.", CDLogType.Gameplay);
    }

    private async UniTask MoveAndDisableIndividual(TamaObject _tama, Vector3 _gatePos)
    {
        // 1. 보정된 게이트 좌표까지 걷기
        await _tama.MoveToAsync(_gatePos, default);
        
        // 2. 게이트 도착 시점에 즉시 비활성화 (개별 연출)
        CDLogger.Log($"[DungeonManager] '{_tama.Data.Name}' 입장 완료.", CDLogType.Gameplay);
        _tama.SetActive(false);
    }
}
