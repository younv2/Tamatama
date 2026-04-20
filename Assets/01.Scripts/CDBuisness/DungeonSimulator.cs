using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using System.Text;
using System.Linq;
using Cysharp.Threading.Tasks;
using System.Threading;

/// <summary>
/// 던전 탐험 로직을 실시간 비동기 시뮬레이션하는 클래스
/// </summary>
public class DungeonSimulator
{
    private DungeonSettingDataElement m_DungeonData;
    public DungeonSettingDataElement DungeonData => m_DungeonData;
    private List<TamaData> m_Party;
    public List<TamaData> Party => m_Party;
    private DungeonMap m_Map;
    public DungeonMap Map => m_Map;

    private float m_TotalSTR, m_TotalAGI, m_TotalINT, m_TotalLUK, m_TotalVIT, m_TotalEND;
    private float m_PartyHP => m_Party.Sum(t => t.HP.CurrentValue);
    private float m_MaxPartyHP => m_Party.Sum(t => t.HP.MaxValue);

    private List<BaseInventoryItemData> m_LootItems = new List<BaseInventoryItemData>();
    private bool m_IsManualRetreat = false;
    private bool m_IsSimulating = false;

    // 현재 위치 및 예약 시스템
    private DungeonRoom m_CurrentRoom;
    public DungeonRoom CurrentRoom => m_CurrentRoom;
    private List<DungeonRoom> m_ReservedPath = new List<DungeonRoom>();
    public List<DungeonRoom> ReservedPath => m_ReservedPath;

    public System.Action<string> OnLogAdded;
    public System.Action<float> OnDecisionWaitStarted;
    public System.Action OnStateChanged;

    public DungeonSimulator(DungeonSettingDataElement _dungeon, List<TamaData> _party)
    {
        m_DungeonData = _dungeon;
        m_Party = _party;
        m_Map = DungeonMapGenerator.Generate(_dungeon);
        CalculateInitialStats();
    }

    private void CalculateInitialStats()
    {
        m_TotalSTR = m_TotalAGI = m_TotalINT = m_TotalLUK = m_TotalVIT = m_TotalEND = 0;
        foreach (var tama in m_Party)
        {
            m_TotalSTR += tama.STR;
            m_TotalAGI += tama.AGI;
            m_TotalINT += tama.INT;
            m_TotalLUK += tama.LUK;
            m_TotalVIT += tama.VIT;
            m_TotalEND += tama.END;
            tama.RefreshDerivedStats();
        }
    }

    public async UniTask StartSimulationAsync(CancellationToken _token)
    {
        if (m_IsSimulating) return;
        m_IsSimulating = true;

        OnLogAdded?.Invoke($"[탐험 시작] {m_DungeonData.Id} 실시간 시뮬레이션 진입");

        m_CurrentRoom = m_Map.StartRoom;
        int step = 1;

        while (m_CurrentRoom != null && IsPartyHealthy() && !m_IsManualRetreat)
        {
            if (_token.IsCancellationRequested) break;

            await SimulateRoomAsync(m_CurrentRoom, step, _token);

            if (m_CurrentRoom.Type == DungeonRoomType.Boss && IsPartyHealthy())
            {
                FinishExploration(true);
                return;
            }

            await UniTask.Delay(1000, cancellationToken: _token);

            m_CurrentRoom = await WaitAndChooseNextRoom(m_CurrentRoom, _token);
            step++;

            if (m_PartyHP < m_MaxPartyHP * 0.15f)
            {
                OnLogAdded?.Invoke("[시스템] 파티의 체력이 위험 수위입니다. 강제 퇴각합니다.");
                m_IsManualRetreat = true;
            }
        }

        FinishExploration(false);
        m_IsSimulating = false;
    }

    private async UniTask SimulateRoomAsync(DungeonRoom _room, int _step, CancellationToken _token)
    {
        bool wasExplored = _room.IsExplored;
        _room.IsExplored = true;
        OnStateChanged?.Invoke(); 
        
        foreach (var tama in m_Party)
            tama.Energy.ChangeCurrentValue(-m_DungeonData.EnergyCostPerRoom);

        if (wasExplored)
        {
            OnLogAdded?.Invoke($"[{_step}단계: {_room.MapPos}] 이미 탐사된 구역을 통과합니다");
            await UniTask.Delay(500, cancellationToken: _token); 
            return;
        }

        OnLogAdded?.Invoke($"[{_step}단계: {_room.MapPos}] {_room.Type} 진입 중");
        await UniTask.Delay(1500, cancellationToken: _token);

        StringBuilder log = new StringBuilder();
        switch (_room.Type)
        {
            case DungeonRoomType.Combat: HandleCombat(log); break;
            case DungeonRoomType.UnknownEvent: HandleUnknownEvent(log); break;
            case DungeonRoomType.Boss: HandleCombat(log, true); break;
        }

        if (log.Length > 0) OnLogAdded?.Invoke(log.ToString());
    }

    private async UniTask<DungeonRoom> WaitAndChooseNextRoom(DungeonRoom _current, CancellationToken _token)
    {
        var allNeighbors = _current.Neighbors;
        var unexplored = allNeighbors.FindAll(r => !r.IsExplored);
        
        if (allNeighbors.Count == 0) return null;

        // 1. 예약 경로 확인 (예약된 방 중 현재 위치와 연결된 곳이 있다면 우선 이동)
        DungeonRoom reservedTarget = m_ReservedPath.FirstOrDefault(r => allNeighbors.Contains(r));
        if (reservedTarget != null)
        {
            OnLogAdded?.Invoke($"[시스템] 예약된 경로로 이동합니다: {reservedTarget.MapPos}");
            m_ReservedPath.Remove(reservedTarget); // 예약 소모
            return reservedTarget;
        }

        // 2. 예약은 되어있으나 현재 위치와 직접 연결되지 않은 경우 -> AI 자율 탐색 중 예약지 방향 우선 고려 가능 (추후 확장)

        // 3. 자율 탐색 (안 가본 방 우선)
        if (unexplored.Count > 0)
        {
            return ChooseNextRoomAI(_current);
        }

        // 4. 막다른 길 대응 (자동 회항)
        OnLogAdded?.Invoke("[시스템] 더 이상 갈 곳이 없습니다. 왔던 길로 돌아갑니다.");
        return allNeighbors[0]; 
    }

    public void ToggleReservation(DungeonRoom _room)
    {
        if (_room == m_CurrentRoom) return;

        if (m_ReservedPath.Contains(_room))
        {
            m_ReservedPath.Remove(_room);
            OnLogAdded?.Invoke($"[시스템] {_room.MapPos} 구역 예약을 취소했습니다.");
        }
        else
        {
            if (m_ReservedPath.Count >= 3)
            {
                OnLogAdded?.Invoke("[시스템] 예약은 최대 3곳까지만 가능합니다.");
                return;
            }
            m_ReservedPath.Add(_room);
            OnLogAdded?.Invoke($"[시스템] {_room.MapPos} 구역을 예약했습니다.");
        }
        OnStateChanged?.Invoke(); // UI 색상 즉시 갱신
    }

    private bool IsPartyHealthy() => m_PartyHP > 0 && !m_Party.Any(t => t.Energy.CurrentValue <= 0);

    private void HandleCombat(StringBuilder _log, bool _isBoss = false)
    {
        _log.Append("[전투] ");
        if (_isBoss) _log.Append("보스 조우! ");
        float diff = _isBoss ? 30f : 15f;
        float power = m_TotalSTR + (m_TotalAGI * 0.5f) + (m_TotalINT * 0.3f);
        if (Random.value < (m_TotalLUK * 0.05f)) { power *= 1.5f; _log.Append("크리티컬! "); }

        if (power > diff)
        {
            _log.Append("승리했습니다.");
            m_LootItems.Add(new BaseInventoryItemData { Id = _isBoss ? "Boss_Token" : "Monster_Drop", Count = 1 });
        }
        else
        {
            float totalDmg = Mathf.Max(10, diff * 5 - (m_TotalEND * 1.5f));
            DistributeDamage(totalDmg);
            foreach (var tama in m_Party) tama.Energy.ChangeCurrentValue(-0.5f);
            _log.Append($"고전했습니다. 파티 피해: {totalDmg:F1}");
        }
    }

    private void HandleUnknownEvent(StringBuilder _log)
    {
        _log.Append("[이벤트] ");
        float luckyChance = 0.5f + (m_TotalLUK * 0.02f);
        if (Random.value < luckyChance)
        {
            _log.Append("보물을 발견했습니다!");
            m_LootItems.Add(new BaseInventoryItemData { Id = "Rare_Treasure", Count = 1 });
        }
        else
        {
            _log.Append("함정에 걸렸습니다!");
            DistributeDamage(20f);
            foreach (var tama in m_Party) tama.Energy.ChangeCurrentValue(-1.0f);
        }
    }

    private void DistributeDamage(float _totalDmg)
    {
        float dmgPerTama = _totalDmg / m_Party.Count;
        foreach (var tama in m_Party) tama.HP.ChangeCurrentValue(-dmgPerTama);
    }

    private DungeonRoom ChooseNextRoomAI(DungeonRoom _current)
    {
        var candidates = _current.Neighbors.FindAll(r => !r.IsExplored);
        if (candidates.Count == 0) return null;

        float avgBold = m_Party.Average(t => t.Tendency.Boldness);
        float avgEffi = m_Party.Average(t => t.Tendency.Efficiency);

        candidates.Sort((a, b) => {
            float scoreA = GetRoomPreferenceScore(a, avgBold, avgEffi);
            float scoreB = GetRoomPreferenceScore(b, avgBold, avgEffi);
            return scoreB.CompareTo(scoreA);
        });

        return candidates[0];
    }

    private float GetRoomPreferenceScore(DungeonRoom _room, float _bold, float _effi)
    {
        float score = 0;
        switch (_room.Type)
        {
            case DungeonRoomType.Boss: score += (_bold >= 50) ? 50 : -20; break;
            case DungeonRoomType.Combat: score += (_bold >= 50) ? 20 : 0; break;
            case DungeonRoomType.UnknownEvent: score += (_effi >= 50) ? 30 : 10; break;
        }
        return score;
    }

    private void FinishExploration(bool _isSuccess)
    {
        if (_isSuccess) CDLogger.Log($"[탐험 성공] 전리품 {m_LootItems.Count}개 획득", CDLogType.Gameplay);
        else if (m_IsManualRetreat) CDLogger.Log("[중도 퇴각] 전리품을 챙겨 복귀했습니다.", CDLogType.Gameplay);
        else CDLogger.LogWarning("[탐험 실패] 탈진 또는 전멸");
    }
}
