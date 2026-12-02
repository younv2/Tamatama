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
    public List<BaseInventoryItemData> LootItems => m_LootItems;
    public long EarnedGold;
    private bool m_IsManualRetreat = false;
    public bool IsManualRetreat => m_IsManualRetreat;
    private bool m_IsSimulating = false;
    private bool m_IsSuccess = false;
    public bool IsSuccess => m_IsSuccess;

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
            // [추가] 전투직(Adventurer, Scout)은 전투 스탯 1.5배 보너스
            bool isCombatJob = (tama.JobType == JobType.Adventurer || tama.JobType == JobType.Scout);
            float bonus = isCombatJob ? 1.5f : 1.0f;

            m_TotalSTR += tama.STR * bonus;
            m_TotalAGI += tama.AGI * bonus;
            m_TotalINT += tama.INT * bonus;
            m_TotalLUK += tama.LUK;
            m_TotalVIT += tama.VIT;
            m_TotalEND += tama.END;
            tama.RefreshDerivedStats();
        }

        // [추가] 성격 기반 기준치 계산
        float avgAudacity = m_Party.Average(t => t.Tendency.Audacity);
        float avgIntegrity = m_Party.Average(t => t.Tendency.Integrity);

        // 도전성(Audacity)에 따른 파티 퇴각 기준점 (과감할수록 낮은 체력에서 버팀: 10%~50%)
        m_RetreatThreshold = Mathf.Lerp(0.5f, 0.1f, avgAudacity / 100f);

        // 규율성(Integrity)에 따른 지름길(방 스킵) 확률 (편법일수록 지름길 발견: 0%~30%)
        m_SkipChance = Mathf.Lerp(0.3f, 0f, avgIntegrity / 100f);
    }

    private float m_RetreatThreshold;
    private float m_SkipChance;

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

            // 1. 규율성 기반 지름길(방 스킵) 로직
            if (step > 1 && m_CurrentRoom.Type != DungeonRoomType.Boss && UnityEngine.Random.value < m_SkipChance)
            {
                OnLogAdded?.Invoke($"[시스템] {step}단계: 편법을 써서 지름길을 발견했습니다! (방 스킵)");
                await UniTask.Delay(500, cancellationToken: _token);
                // 바로 다음 결정을 위한 방 찾기로 건너뜀 (현재 방 시뮬레이션 안함)
            }
            else
            {
                await SimulateRoomAsync(m_CurrentRoom, step, _token);

                if (m_CurrentRoom.Type == DungeonRoomType.Boss && IsPartyHealthy())
                {
                    FinishExploration(true);
                    return;
                }
            }

            await UniTask.Delay(1000, cancellationToken: _token);
            m_CurrentRoom = await WaitAndChooseNextRoom(m_CurrentRoom, _token);
            step++;

            // 2. 도전성 기반 조기 퇴각 체크
            if (m_PartyHP / m_MaxPartyHP < m_RetreatThreshold)
            {
                OnLogAdded?.Invoke("[시스템] 파티의 체력이 위험 수치입니다. 안전을 위해 퇴각을 결정합니다.");
                m_IsManualRetreat = true;
            }
        }

        FinishExploration(false);
        m_IsSimulating = false;
    }

    private async UniTask SimulateRoomAsync(DungeonRoom _room, int _step, CancellationToken _token)
    {
        // 예약지에 도착했다면 예약 리스트에서 제거
        if (m_ReservedPath.Contains(_room))
        {
            m_ReservedPath.Remove(_room);
            OnLogAdded?.Invoke($"[시스템] 예약 구역에 진입했습니다: {_room.MapPos}");
        }

        bool wasExplored = _room.IsExplored;
        _room.IsExplored = true;
        OnStateChanged?.Invoke(); 
        
        foreach (var tama in m_Party)
        {
            // [추가] 생활직(전투직 및 Novice 제외)은 에너지 소모 2배
            bool isCombatJob = (tama.JobType == JobType.Adventurer || tama.JobType == JobType.Scout);
            bool isNovice = (tama.JobType == JobType.Novice);
            float energyMult = (isCombatJob || isNovice) ? 1.0f : 2.0f;

            tama.Energy.ChangeCurrentValue(-m_DungeonData.EnergyCostPerRoom * energyMult);
        }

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
            case DungeonRoomType.Gathering: HandleGathering(_room, log); break;
            case DungeonRoomType.Boss: HandleCombat(log, true); break;
        }

        if (log.Length > 0) OnLogAdded?.Invoke(log.ToString());
    }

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
            
            // [수정] 딕셔너리 보상 지급
            var lootPool = _isBoss ? m_DungeonData.BossLootItem : m_DungeonData.NormalLootItem;
            if (lootPool != null)
            {
                foreach (var kvp in lootPool)
                {
                    m_LootItems.Add(new BaseInventoryItemData { Id = kvp.Key, Count = (int)kvp.Value });
                }
            }
            
            // [경제 시스템] 승리 시 골드 획득 (난이도 및 럭에 비례)
            long goldDrop = (long)(Random.Range(500, 1500) * (_isBoss ? 5 : 1) * (1 + m_TotalLUK * 0.05f));
            EarnedGold += goldDrop;
            _log.Append($" ({goldDrop} Gold 획득)");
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
            
            if (m_DungeonData.EventLootItem != null)
            {
                foreach (var kvp in m_DungeonData.EventLootItem)
                {
                    m_LootItems.Add(new BaseInventoryItemData { Id = kvp.Key, Count = (int)kvp.Value });
                }
            }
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

        float avgAudacity = m_Party.Average(t => t.Tendency.Audacity);
        float avgIntegrity = m_Party.Average(t => t.Tendency.Integrity);

        candidates.Sort((a, b) => {
            float scoreA = GetRoomPreferenceScore(a, avgAudacity, avgIntegrity);
            float scoreB = GetRoomPreferenceScore(b, avgAudacity, avgIntegrity);
            return scoreB.CompareTo(scoreA);
        });

        return candidates[0];
    }

    private float GetRoomPreferenceScore(DungeonRoom _room, float _audacity, float _integrity)
    {
        float score = 0;
        switch (_room.Type)
        {
            case DungeonRoomType.Boss: 
                // 도전성이 높을수록 보스를 선호, 규율성이 높을수록 정석 탐험(보스) 선호
                score += (_audacity >= 50) ? 50 : -20; 
                score += (_integrity >= 50) ? 20 : 0;
                break;
            case DungeonRoomType.Combat: 
                // 도전성이 높으면 전투 선호
                score += (_audacity >= 50) ? 30 : 0; 
                break;
            case DungeonRoomType.UnknownEvent: 
                // 규율성이 낮으면(편법) 이벤트방 선호 (대박 노림)
                score += (_integrity < 50) ? 40 : 10; 
                break;
            case DungeonRoomType.Gathering: 
                // 규율성이 높으면 성실한 채집 선호
                score += (_integrity >= 50) ? 40 : 20; 
                break;
        }
        return score;
    }

    private void FinishExploration(bool _isSuccess)
    {
        m_IsSuccess = _isSuccess;
        if (_isSuccess) CDLogger.Log($"[탐험 성공] 전리품 {m_LootItems.Count}개 획득", CDLogType.Gameplay);
        else if (m_IsManualRetreat) CDLogger.Log("[중도 퇴각] 전리품을 챙겨 복귀했습니다.", CDLogType.Gameplay);
        else CDLogger.LogWarning("[탐험 실패] 탈진 또는 전멸");
    }

    private void HandleGathering(DungeonRoom _room, StringBuilder _log)
    {
        _log.Append("[채집] ");
        if (string.IsNullOrEmpty(_room.RewardItemId))
        {
            _log.Append("특별한 것을 찾지 못했습니다.");
            return;
        }

        // 채집 보상 개수 가져오기
        long count = 1;
        if (m_DungeonData.GatheringLootItem.TryGetValue(_room.RewardItemId, out var c)) count = c;

        m_LootItems.Add(new BaseInventoryItemData { Id = _room.RewardItemId, Count = (int)count });
        
        string itemName = LocalizingManager.Instance.GetText(LocalizationCategory.ItemName, _room.RewardItemId);
        _log.Append($"'{itemName}' x{count}을(를) 채집했습니다!");
    }

    private async UniTask<DungeonRoom> WaitAndChooseNextRoom(DungeonRoom _current, CancellationToken _token)
    {
        var allNeighbors = _current.Neighbors;
        var unexplored = allNeighbors.FindAll(r => !r.IsExplored);
        
        if (allNeighbors.Count == 0) return null;

        // 1. 유효한 예약이 있는지 확인 (가장 먼저 예약한 순서대로)
        if (m_ReservedPath.Count > 0)
        {
            DungeonRoom target = m_ReservedPath[0];
            DungeonRoom nextStep = GetNextStepTowards(_current, target);
            
            if (nextStep != null)
            {
                OnLogAdded?.Invoke($"[시스템] 예약지를 향해 이동합니다: {nextStep.MapPos}");
                return nextStep;
            }
            else
            {
                // 도달할 수 없는 예약지는 자동 취소
                m_ReservedPath.RemoveAt(0);
                OnStateChanged?.Invoke();
            }
        }

        // 2. 자율 탐색 (안 가본 방 우선)
        if (unexplored.Count > 0)
        {
            return ChooseNextRoomAI(_current);
        }

        // 3. 막다른 길 대응 (자동 회항)
        OnLogAdded?.Invoke("[시스템] 더 이상 갈 곳이 없습니다. 왔던 길로 돌아갑니다.");
        return allNeighbors[0]; 
    }

    /// <summary>
    /// 목표 방까지 가기 위한 다음 이웃 방을 계산 (BFS 최단거리)
    /// </summary>
    private DungeonRoom GetNextStepTowards(DungeonRoom _start, DungeonRoom _target)
    {
        if (_start == _target) return null;
        
        var queue = new Queue<(DungeonRoom current, DungeonRoom firstStep)>();
        var visited = new HashSet<DungeonRoom>();
        
        foreach (var neighbor in _start.Neighbors)
        {
            if (neighbor == _target) return neighbor;
            queue.Enqueue((neighbor, neighbor));
            visited.Add(neighbor);
        }
        visited.Add(_start);

        while (queue.Count > 0)
        {
            var (current, firstStep) = queue.Dequeue();
            foreach (var next in current.Neighbors)
            {
                if (next == _target) return firstStep;
                if (!visited.Contains(next))
                {
                    visited.Add(next);
                    queue.Enqueue((next, firstStep));
                }
            }
        }
        return null;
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
        OnStateChanged?.Invoke(); 
    }

    private bool IsPartyHealthy() => m_PartyHP > 0 && !m_Party.Any(t => t.Energy.CurrentValue <= 0);
}

