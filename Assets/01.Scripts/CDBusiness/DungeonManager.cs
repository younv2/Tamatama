using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Linq;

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
    private List<DungeonSimulator> m_ActiveSimulators = new List<DungeonSimulator>();
    public List<DungeonSimulator> ActiveSimulators => m_ActiveSimulators;

    public async UniTask StartExpeditionAsync(DungeonSettingDataElement _data, List<TamaData> _party)
    {
        // [중요] 목적지를 그리드 중심점으로 강제 보정
        Vector2Int gateCell = GridManager.Instance.WorldToCell(m_GatePosition);
        Vector3 snappedGatePos = GridManager.Instance.CellToWorld(gateCell);
        
        CDLogger.Log($"[DungeonManager] {_party.Count}명의 타마 파견 시작.", CDLogType.Gameplay);

        List<TamaObject> tamaObjs = TamaManager.Instance.GetTamaObjects(_party);
        if (tamaObjs.Count == 0) return;

        // 1. 게이트 입장 연출
        List<UniTask> individualMoveTasks = new List<UniTask>();
        foreach (var tama in tamaObjs)
        {
            individualMoveTasks.Add(MoveAndDisableIndividual(tama, snappedGatePos));
        }
        await UniTask.WhenAll(individualMoveTasks);

        // 2. 실시간 시뮬레이터 생성 및 리스트 등록
        var simulator = new DungeonSimulator(_data, _party);
        m_ActiveSimulators.Add(simulator);
        
        CDLogger.Log($"[DungeonManager] '{_data.Id}' 탐험이 활성화되었습니다. (현재 진행 중: {m_ActiveSimulators.Count})", CDLogType.Gameplay);

        // 시뮬레이션 시작 (비동기)
        await simulator.StartSimulationAsync(default);

        // [추가] 결과 팝업 표시 및 확인 대기
        var resultPopup = UIManager.Instance.ShowPopup<DungeonResultPopup>(CanvasType.System_Overlay);
        if (resultPopup != null)
        {
            var tcs = new UniTaskCompletionSource();
            await resultPopup.SetData(simulator, () => tcs.TrySetResult());
            await tcs.Task; // 유저가 확인 버튼을 누를 때까지 대기
        }

        // [추가] 던전 클리어 역사 기록 (성공 시)
        // 일단 HP가 남은 대원이 있으면 성공으로 간주하는 로직 (나중엔 simulator 내부 성공여부 판정 활용 가능)
        if (tamaObjs.Any(t => t.Data.HP.CurrentValue > 0))
        {
            VillageHistoryManager.Instance.RecordEvent("VillageHistory_DungeonClear", _data.Id);
            EventBus.Publish(new DungeonClearEvent { DungeonId = _data.Id });
        }

        // 3. 탐험 종료 후 전리품 및 골드 분배 (살아있는 대원만)
        m_ActiveSimulators.Remove(simulator);

        var survivors = tamaObjs.FindAll(t => t.Data.HP.CurrentValue > 0);
        if (survivors.Count > 0)
        {
            // 골드 분배 (1/n)
            long goldPerTama = simulator.EarnedGold / survivors.Count;
            if (goldPerTama > 0)
            {
                foreach (var t in survivors) t.Data.AddGold(goldPerTama);
                CDLogger.Log($"[던전 보상] 대원들이 각각 {goldPerTama} 골드를 나누어 가졌습니다.", CDLogType.Gameplay);
            }

            // 아이템 분배 (랜덤하게 분배)
            foreach (var item in simulator.LootItems)
            {
                var luckyTama = survivors[UnityEngine.Random.Range(0, survivors.Count)];
                luckyTama.Data.AddItem(item);
            }
        }

        foreach (var t in tamaObjs)
        {
            // (0,0) 근처의 안전한 위치를 찾거나 랜덤한 위치로 복귀시킴
            Vector2Int safeCell = GridManager.Instance.GetNearestWalkableCell(Vector2Int.zero, 5);
            t.transform.position = GridManager.Instance.CellToWorld(safeCell);
            t.SetActive(true);
            
            // 귀환 후 행동을 위해 AI 재시작
            t.Behavior?.RestartLoop();
        }
        
        CDLogger.Log($"[DungeonManager] '{_data.Id}' 탐험 종료. 대원들이 돌아왔습니다.", CDLogType.Gameplay);
    }

    /// <summary>
    /// 특정 시뮬레이터의 미니맵 팝업을 엽니다.
    /// </summary>
    public void OpenDungeonMiniMap(DungeonSimulator _simulator)
    {
        var popup = UIManager.Instance.ShowPopup<DungeonMiniMapPopup>(CanvasType.HUD_Overlay);
        if (popup != null)
        {
            popup.Init(_simulator, _simulator.Map, _simulator.Party);
        }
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
