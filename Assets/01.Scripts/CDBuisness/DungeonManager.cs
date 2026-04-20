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
    private DungeonSimulator m_CurrentSimulator;

    public async UniTask StartExpeditionAsync(DungeonSettingDataElement _data, List<TamaData> _party)
    {
        // [중요] 목적지를 그리드 중심점으로 강제 보정
        Vector2Int gateCell = GridManager.Instance.WorldToCell(m_GatePosition);
        Vector3 snappedGatePos = GridManager.Instance.CellToWorld(gateCell);
        
        CDLogger.Log($"[DungeonManager] {_party.Count}명의 타마 파견 시작.", CDLogType.Gameplay);

        var tamaObjs = TamaManager.Instance.GetTamaObjects(_party);
        if (tamaObjs.Count == 0) return;

        // 1. 게이트 입장 연출
        List<UniTask> individualMoveTasks = new List<UniTask>();
        foreach (var tama in tamaObjs)
        {
            individualMoveTasks.Add(MoveAndDisableIndividual(tama, snappedGatePos));
        }
        await UniTask.WhenAll(individualMoveTasks);

        // 2. [변경] 실시간 시뮬레이션 시작
        m_CurrentSimulator = new DungeonSimulator(_data, _party);
        
        // TODO: UI 매니저를 통해 미니맵 팝업을 띄우고 m_CurrentSimulator를 연동
        // var popup = UIManager.Instance.ShowPopup<DungeonMiniMapPopup>();
        // popup.Init(m_CurrentSimulator);

        await m_CurrentSimulator.StartSimulationAsync(default);

        // 3. 마을로 귀환
        foreach (var t in tamaObjs)
        {
            t.transform.position = Vector3.zero;
            t.SetActive(true);
        }
        
        m_CurrentSimulator = null;
        CDLogger.Log("[DungeonManager] 탐험 종료. 대원들이 돌아왔습니다.", CDLogType.Gameplay);
    }

    /// <summary>
    /// UI(미니맵)에서 유저가 방을 선택했을 때 시뮬레이터에 알림
    /// </summary>
    public void NotifyUserRoomSelection(DungeonRoom _room)
    {
        m_CurrentSimulator?.SelectRoomByUser(_room);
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
