using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using System.Text;
using System.Linq;
using Cysharp.Threading.Tasks;
using System.Threading;

/// <summary>
/// 던전 탐험 로직을 실시간 비동기 시뮬레이션하는 클래스
/// 개별 타마의 StatBase(HP, Energy)를 실시간으로 수정하며 UI와 연동합니다.
/// </summary>
public class DungeonSimulator
{
    private DungeonSettingDataElement m_DungeonData;
    public DungeonSettingDataElement DungeonData => m_DungeonData;
    private List<TamaData> m_Party;
    public List<TamaData> Party => m_Party;
    private DungeonMap m_Map;
    public DungeonMap Map => m_Map;

    // 파티 전체 합산 스탯 (계산용)
    private float m_TotalSTR, m_TotalAGI, m_TotalINT, m_TotalLUK, m_TotalVIT, m_TotalEND;
    private float m_PartyHP => m_Party.Sum(t => t.HP.CurrentValue);
    private float m_MaxPartyHP => m_Party.Sum(t => t.HP.MaxValue);

    // 보상 관련
    private List<BaseInventoryItemData> m_LootItems = new();
    private bool m_IsManualRetreat = false;
    private bool m_IsSimulating = false;

    // 이벤트 선택 제어
    private DungeonRoom m_UserSelectedRoom = null;
    private bool m_UserConfirmedEvent = false;

    // UI 콜백 추가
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

        CDLogger.Log($"[탐험 시작] {m_DungeonData.Id} | 실시간 시뮬레이션 진입", CDLogType.Gameplay);

        DungeonRoom currentRoom = m_Map.StartRoom;
        int step = 1;

        while (currentRoom != null && IsPartyHealthy() && !m_IsManualRetreat)
        {
            if (_token.IsCancellationRequested) break;

            // 1. 방 시뮬레이션 (전투, 이벤트 등)
            await SimulateRoomAsync(currentRoom, step, _token);

            if (currentRoom.Type == DungeonRoomType.Boss && IsPartyHealthy())
            {
                FinishExploration(true);
                return;
            }

            // 2. 이동 대기 연출 (미니맵 상의 아이콘 이동 시간 느낌)
            await UniTask.Delay(1000, cancellationToken: _token);

            // 3. [핵심] 다음 갈림길 선택 - 유저 대기 시스템
            currentRoom = await WaitAndChooseNextRoom(currentRoom, _token);
            step++;

            // 퇴각 조건 (유저 개입 가능하게 확장 가능)
            if (m_PartyHP < m_MaxPartyHP * 0.15f)
            {
                CDLogger.LogWarning("파티의 체력이 위험 수위입니다! 강제 퇴각합니다.");
                m_IsManualRetreat = true;
            }
        }

        FinishExploration(false);
        m_IsSimulating = false;
    }

    private async UniTask SimulateRoomAsync(DungeonRoom _room, int _step, CancellationToken _token)
    {
        _room.IsExplored = true;
        OnStateChanged?.Invoke(); // 상태 변경 알림 (미니맵 갱신용)
        
        // 이동 시 전원 지구력 소모
        foreach (var tama in m_Party)
            tama.Energy.ChangeCurrentValue(-m_DungeonData.EnergyCostPerRoom);

        OnLogAdded?.Invoke($"[{_step}단계: {_room.MapPos}] {_room.Type} 진입 중...");
        
        // 방 내부 행동 연출 시간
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

    /// <summary>
    /// 갈림길에서 유저의 선택을 대기하거나, 시간이 지나면 AI가 선택합니다.
    /// </summary>
    private async UniTask<DungeonRoom> WaitAndChooseNextRoom(DungeonRoom _current, CancellationToken _token)
    {
        var candidates = _current.Neighbors.FindAll(r => !r.IsExplored);
        if (candidates.Count == 0) return null;
        if (candidates.Count == 1) return candidates[0]; // 길이 하나면 바로 진행

        // 갈림길 발생! 유저에게 알림을 보내고 대기
        float waitTime = DataManager.Instance.GameData.GlobalConfigSettingData.WaitDungeonEventTime;
        if (waitTime <= 0) waitTime = 5.0f; // 기본 5초

        OnLogAdded?.Invoke($"갈림길 발견! {waitTime}초 내에 방향을 선택해 주세요.");
        OnDecisionWaitStarted?.Invoke(waitTime); // UI 타이머 시작 알림

        m_UserSelectedRoom = null;
        float elapsed = 0;
        
        while (elapsed < waitTime)
        {
            if (m_UserSelectedRoom != null) 
            {
                OnLogAdded?.Invoke($"유저의 지시를 따릅니다: {m_UserSelectedRoom.MapPos}");
                return m_UserSelectedRoom;
            }
            
            await UniTask.Yield(_token);
            elapsed += Time.deltaTime;
        }

        // 시간이 지나면 AI가 성격대로 선택
        OnLogAdded?.Invoke("시간이 지났습니다. 타마들이 스스로 판단합니다.");
        return ChooseNextRoomAI(_current);
    }

    // 유저가 UI 상에서 방을 클릭했을 때 호출할 메서드
    public void SelectRoomByUser(DungeonRoom _room) => m_UserSelectedRoom = _room;

    private bool IsPartyHealthy() => m_PartyHP > 0 && !m_Party.Any(t => t.Energy.CurrentValue <= 0);

    private void HandleCombat(StringBuilder _log, bool _isBoss = false)
    {
        _log.Append("⚔️ 전투 발생! ");
        float diff = _isBoss ? 30f : 15f;
        float power = m_TotalSTR + (m_TotalAGI * 0.5f) + (m_TotalINT * 0.3f);
        
        if (Random.value < (m_TotalLUK * 0.05f)) { power *= 1.5f; _log.Append("💥크리티컬! "); }

        if (power > diff)
        {
            _log.Append("승리했습니다.");
            // 보상을 아이템 객체로 생성하여 리스트에 추가 (이후 짐꾼 인벤토리 분배 로직으로 확장 가능)
            m_LootItems.Add(new BaseInventoryItemData { Id = _isBoss ? "Boss_Token" : "Monster_Drop", Count = 1 });
        }
        else
        {
            float totalDmg = Mathf.Max(10, diff * 5 - (m_TotalEND * 1.5f));
            DistributeDamage(totalDmg);
            foreach (var tama in m_Party) tama.Energy.ChangeCurrentValue(-0.5f);
            _log.Append($"고전했습니다. (파티 피해: {totalDmg:F1})");
        }
    }

    private void HandleUnknownEvent(StringBuilder _log)
    {
        _log.Append("❓ 이벤트! ");
        float luckyChance = 0.5f + (m_TotalLUK * 0.02f);
        if (Random.value < luckyChance)
        {
            _log.Append("💎 [Lucky] 보물을 발견했습니다!");
            m_LootItems.Add(new BaseInventoryItemData { Id = "Rare_Treasure", Count = 1 });
        }
        else
        {
            _log.Append("⚠️ [Unlucky] 함정에 걸렸습니다!");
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
        if (_isSuccess) CDLogger.Log($"[탐험 성공] 전리품({m_LootItems.Count}개) 획득!", CDLogType.Gameplay);
        else if (m_IsManualRetreat) CDLogger.Log($"[중도 퇴각] 전리품을 챙겨 복귀했습니다.", CDLogType.Gameplay);
        else CDLogger.LogWarning($"[탐험 실패] 탈진 또는 전멸!");

        // 나중에 짐꾼이 있다면 전리품을 짐꾼 인벤토리에 우선적으로 쏟아넣는 로직 추가 예정
    }
}
