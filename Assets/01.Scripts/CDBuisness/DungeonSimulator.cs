using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using System.Text;
using System.Linq;

/// <summary>
/// 던전 탐험 로직을 시뮬레이션하는 클래스
/// 개별 타마의 StatBase(HP, Energy)를 직접 수정하여 결과를 반영합니다.
/// </summary>
public class DungeonSimulator
{
    private DungeonSettingDataElement m_DungeonData;
    private List<TamaData> m_Party;
    private DungeonMap m_Map;

    // 파티 전체 합산 스탯 (계산용)
    private float m_TotalSTR, m_TotalAGI, m_TotalINT, m_TotalLUK, m_TotalVIT, m_TotalEND;
    private float m_PartyHP => m_Party.Sum(t => t.HP.CurrentValue);
    private float m_MaxPartyHP => m_Party.Sum(t => t.HP.MaxValue);

    // 보상 관련
    private List<string> m_LootItems = new();
    private bool m_IsManualRetreat = false;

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

            // 주스탯 기반 상세 수치 갱신
            tama.RefreshDerivedStats();
        }
    }

    public void StartSimulation()
    {
        CDLogger.Log($"[탐험 시작] {m_DungeonData.Id} | 파티원: {m_Party.Count}명", CDLogType.Gameplay);

        DungeonRoom currentRoom = m_Map.StartRoom;
        int step = 1;

        while (currentRoom != null && IsPartyHealthy())
        {
            SimulateRoom(currentRoom, step);

            if (currentRoom.Type == DungeonRoomType.Boss && IsPartyHealthy())
            {
                FinishExploration(true);
                return;
            }

            // [AI 선택] 다음 방 결정
            currentRoom = ChooseNextRoomAI(currentRoom);
            step++;

            // 유저/AI의 중도 퇴각 판단 (HP가 20% 이하일 때)
            if (m_PartyHP < m_MaxPartyHP * 0.2f)
            {
                m_IsManualRetreat = true;
                break;
            }
        }

        FinishExploration(false);
    }

    private bool IsPartyHealthy()
    {
        // 한 명이라도 지구력이 0이거나, 파티 전체 HP가 0이면 실패
        bool isExhausted = m_Party.Any(t => t.Energy.CurrentValue <= 0);
        return m_PartyHP > 0 && !isExhausted;
    }

    private void SimulateRoom(DungeonRoom _room, int _step)
    {
        _room.IsExplored = true;
        
        // 이동 시 전원 지구력 소모
        foreach (var tama in m_Party)
        {
            tama.Energy.ChangeCurrentValue(-m_DungeonData.EnergyCostPerRoom);
        }

        StringBuilder log = new StringBuilder();
        log.Append($"[{_step}단계: {_room.MapPos}] ");

        switch (_room.Type)
        {
            case DungeonRoomType.Start:
                log.Append("🚩 게이트 입장.");
                break;
            case DungeonRoomType.Combat:
                HandleCombat(log);
                break;
            case DungeonRoomType.UnknownEvent:
                HandleUnknownEvent(log);
                break;
            case DungeonRoomType.Boss:
                log.Append("👿 보스 조우! ");
                HandleCombat(log, true);
                break;
        }

        CDLogger.Log(log.ToString(), CDLogType.Gameplay);
    }

    private void HandleCombat(StringBuilder _log, bool _isBoss = false)
    {
        _log.Append("⚔️ 전투 발생! ");
        float diff = _isBoss ? 30f : 15f;
        float power = m_TotalSTR + (m_TotalAGI * 0.5f) + (m_TotalINT * 0.3f);
        
        if (Random.value < (m_TotalLUK * 0.05f)) { power *= 1.5f; _log.Append("💥크리티컬! "); }

        if (power > diff)
        {
            _log.Append("승리했습니다.");
            m_LootItems.Add(_isBoss ? "Boss_Token" : "Monster_Drop");
        }
        else
        {
            float totalDmg = Mathf.Max(10, diff * 5 - (m_TotalEND * 1.5f));
            DistributeDamage(totalDmg); // 파티원에게 데미지 분배
            
            // 고전 시 전원 추가 지구력 소모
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
            m_LootItems.Add("Rare_Treasure");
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
        foreach (var tama in m_Party)
        {
            tama.HP.ChangeCurrentValue(-dmgPerTama);
        }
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
        if (_isSuccess)
        {
            CDLogger.Log($"[탐험 성공] 모든 전리품({m_LootItems.Count}개)을 획득했습니다!", CDLogType.Gameplay);
        }
        else if (m_IsManualRetreat)
        {
            CDLogger.Log($"[중도 퇴각] 안전하게 모든 전리품({m_LootItems.Count}개)을 챙겨 돌아왔습니다.", CDLogType.Gameplay);
        }
        else
        {
            int penaltyCount = Mathf.RoundToInt(m_LootItems.Count * 0.3f);
            CDLogger.LogWarning($"[탐험 실패] 탈진 또는 전멸! {penaltyCount}개만 겨우 챙겼습니다.");
        }

        foreach (var tama in m_Party)
        {
            CDLogger.Log($"{tama.Name} 최종 상태 - HP: {tama.HP.CurrentValue:F0}, Energy: {tama.Energy.CurrentValue:F1}", CDLogType.Gameplay);
        }
    }
}
