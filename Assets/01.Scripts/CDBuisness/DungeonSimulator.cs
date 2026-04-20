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

    private DungeonRoom m_UserSelectedRoom = null;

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

        DungeonRoom currentRoom = m_Map.StartRoom;
        int step = 1;

        while (currentRoom != null && IsPartyHealthy() && !m_IsManualRetreat)
        {
            if (_token.IsCancellationRequested) break;

            await SimulateRoomAsync(currentRoom, step, _token);

            if (currentRoom.Type == DungeonRoomType.Boss && IsPartyHealthy())
            {
                FinishExploration(true);
                return;
            }

            await UniTask.Delay(1000, cancellationToken: _token);

            currentRoom = await WaitAndChooseNextRoom(currentRoom, _token);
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
            case DungeonRoomType.Combat:
                HandleCombat(log);
                break;
            case DungeonRoomType.UnknownEvent:
                HandleUnknownEvent(log);
                break;
            case DungeonRoomType.Boss:
                HandleCombat(log, true);
                break;
        }

        if (log.Length > 0) OnLogAdded?.Invoke(log.ToString());
    }

    private async UniTask<DungeonRoom> WaitAndChooseNextRoom(DungeonRoom _current, CancellationToken _token)
    {
        var allNeighbors = _current.Neighbors;
        var unexplored = allNeighbors.FindAll(r => !r.IsExplored);
        
        if (allNeighbors.Count == 0) return null;

        // 갈림길이나 막다른 길에서 유저가 미리 클릭해둔 방이 있다면 그쪽으로 우선 이동
        if (m_UserSelectedRoom != null && allNeighbors.Contains(m_UserSelectedRoom))
        {
            var target = m_UserSelectedRoom;
            OnLogAdded?.Invoke($"유저의 지시를 따릅니다: {target.MapPos}");
            m_UserSelectedRoom = null;
            return target;
        }

        // 안 가본 길이 있다면 AI가 자율적으로 즉시 선택하여 전진 (멈추지 않음)
        if (unexplored.Count > 0)
        {
            return ChooseNextRoomAI(_current);
        }

        // 막다른 길이라면 자동으로 되돌아감
        OnLogAdded?.Invoke("더 이상 갈 곳이 없습니다. 왔던 길로 돌아갑니다.");
        return allNeighbors[0]; 
    }

    public void SelectRoomByUser(DungeonRoom _room) => m_UserSelectedRoom = _room;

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
