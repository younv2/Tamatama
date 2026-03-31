using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using System.Text;
using System.Linq;

/// <summary>
/// 던전 탐험 로직을 시뮬레이션하는 클래스
/// 개별 지구력, 성향 기반 AI 선택, 보상 패널티 로직 포함
/// </summary>
public class DungeonSimulator
{
    private DungeonSettingDataElement m_DungeonData;
    private List<TamaData> m_Party;
    private DungeonMap m_Map;

    // 파티원별 개별 지구력 관리
    private Dictionary<string, float> m_CurrentEnergies = new();
    private Dictionary<string, float> m_MaxEnergies = new();

    // 파티 합산 스탯
    private float m_TotalSTR, m_TotalAGI, m_TotalINT, m_TotalLUK, m_TotalVIT, m_TotalEND;
    private float m_PartyHP;
    private float m_MaxPartyHP;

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

            // 개별 지구력: VIT * 2 + END
            float maxE = tama.VIT * 2f + tama.END;
            m_MaxEnergies[tama.TamaId] = maxE;
            m_CurrentEnergies[tama.TamaId] = maxE;
        }

        m_MaxPartyHP = (m_TotalVIT * 20) + (m_TotalEND * 10);
        m_PartyHP = m_MaxPartyHP;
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

            // 유저의 중도 퇴각 시뮬레이션 (예: HP가 30% 이하일 때 50% 확률로 퇴각 결정)
            if (m_PartyHP < m_MaxPartyHP * 0.3f && Random.value > 0.5f)
            {
                m_IsManualRetreat = true;
                break;
            }
        }

        FinishExploration(false);
    }

    private bool IsPartyHealthy()
    {
        // 한 명이라도 지구력 0이면 탈진 (실패)
        bool isExhausted = m_CurrentEnergies.Values.Any(e => e <= 0);
        return m_PartyHP > 0 && !isExhausted;
    }

    private void SimulateRoom(DungeonRoom _room, int _step)
    {
        _room.IsExplored = true;
        
        // 이동 시 전원 지구력 소모
        foreach (var id in m_CurrentEnergies.Keys.ToList())
        {
            m_CurrentEnergies[id] -= m_DungeonData.EnergyCostPerRoom;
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
            float dmg = Mathf.Max(10, diff * 5 - (m_TotalEND * 1.5f));
            m_PartyHP -= dmg;
            // 고전 시 전원 추가 지구력 소모
            foreach (var id in m_CurrentEnergies.Keys.ToList()) m_CurrentEnergies[id] -= 0.5f;
            _log.Append($"고전했습니다. (피해: {dmg:F1})");
        }
    }

    private void HandleUnknownEvent(StringBuilder _log)
    {
        _log.Append("❓ 이벤트! ");
        
        // LUK 비중에 따라 Lucky 확률 결정 (기본 50% + LUK 보너스)
        float luckyChance = 0.5f + (m_TotalLUK * 0.02f);
        
        if (Random.value < luckyChance)
        {
            _log.Append("💎 [Lucky] 보물을 발견했습니다!");
            m_LootItems.Add("Rare_Treasure");
        }
        else
        {
            _log.Append("⚠️ [Unlucky] 함정에 걸렸습니다!");
            m_PartyHP -= 20f;
            foreach (var id in m_CurrentEnergies.Keys.ToList()) m_CurrentEnergies[id] -= 1.0f;
        }
    }

    private DungeonRoom ChooseNextRoomAI(DungeonRoom _current)
    {
        var candidates = _current.Neighbors.FindAll(r => !r.IsExplored);
        if (candidates.Count == 0) return null;

        // 파티의 평균 성향 계산
        float avgBold = m_Party.Average(t => t.Tendency.Boldness);
        float avgEffi = m_Party.Average(t => t.Tendency.Efficiency);

        // 성향에 따른 가중치 정렬
        candidates.Sort((a, b) => {
            float scoreA = GetRoomPreferenceScore(a, avgBold, avgEffi);
            float scoreB = GetRoomPreferenceScore(b, avgBold, avgEffi);
            return scoreB.CompareTo(scoreA); // 점수 높은 쪽 우선
        });

        return candidates[0];
    }

    private float GetRoomPreferenceScore(DungeonRoom _room, float _bold, float _effi)
    {
        float score = 0;
        switch (_room.Type)
        {
            case DungeonRoomType.Boss:
                score += (_bold >= 50) ? 50 : -20; // 용감하면 보스 선호
                break;
            case DungeonRoomType.Combat:
                score += (_bold >= 50) ? 20 : 0;  // 용감하면 전투 선호
                break;
            case DungeonRoomType.UnknownEvent:
                score += (_effi >= 50) ? 30 : 10; // 효율적이면 이벤트(?) 선호
                break;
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
            CDLogger.LogWarning($"[탐험 실패] 탈진 또는 전멸! 전리품 중 {penaltyCount}개만 겨우 챙겼습니다. (나머지는 유실)");
        }

        // 개별 남은 지구력 상태 보고
        foreach (var tama in m_Party)
        {
            CDLogger.Log($"{tama.Name}의 남은 지구력: {m_CurrentEnergies[tama.TamaId]:F1}", CDLogType.Gameplay);
        }
    }
}
