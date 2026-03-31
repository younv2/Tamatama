using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using System.Text;

/// <summary>
/// 던전 탐험 로직을 시뮬레이션하는 클래스 (전투 장면 없이 로그로 처리)
/// </summary>
public class DungeonSimulator
{
    private DungeonSettingDataElement m_DungeonData;
    private List<TamaData> m_Party;

    // 파티 합산 스탯
    private float m_TotalSTR, m_TotalAGI, m_TotalINT, m_TotalLUK, m_TotalVIT, m_TotalEND;
    private float m_CurrentHP;
    private float m_MaxHP;

    public DungeonSimulator(DungeonSettingDataElement _dungeon, List<TamaData> _party)

    {
        m_DungeonData = _dungeon;
        m_Party = _party;
        CalculatePartyStats();
    }

    private void CalculatePartyStats()
    {
        m_TotalSTR = m_TotalAGI = m_TotalINT = m_TotalLUK = m_TotalVIT = m_TotalEND = 0;
        foreach (var tama in m_Party)
        {
            // TamaData의 속성 프로퍼티를 사용하여 접근
            m_TotalSTR += tama.STR;
            m_TotalAGI += tama.AGI;
            m_TotalINT += tama.INT;
            m_TotalLUK += tama.LUK;
            m_TotalVIT += tama.VIT;
            m_TotalEND += tama.END;
        }
        
        // VIT와 END를 기반으로 파티 전체 체력 결정 (기획 반영)
        m_MaxHP = (m_TotalVIT * 20) + (m_TotalEND * 10); // 기본 체력 공식
        m_CurrentHP = m_MaxHP;
    }

    public void StartSimulation()
    {
        CDLogger.Log($"[던전 탐험 시작] 던전: {m_DungeonData.Id} | 파티 인원: {m_Party.Count}명", CDLogType.Gameplay);
        CDLogger.Log($"[파티 합산 스탯] STR:{m_TotalSTR} AGI:{m_TotalAGI} INT:{m_TotalINT} LUK:{m_TotalLUK} VIT:{m_TotalVIT} END:{m_TotalEND} HP:{m_CurrentHP}", CDLogType.Gameplay);

        int currentRoom = 1;
        while (currentRoom <= m_DungeonData.RoomCount && m_CurrentHP > 0)
        {
            SimulateRoom(currentRoom);
            currentRoom++;
        }

        if (m_CurrentHP <= 0)
            CDLogger.LogWarning($"[탐험 실패] {m_DungeonData.Id}에서 파티가 전멸했습니다...");
        else
            CDLogger.Log($"[탐험 완료] {m_DungeonData.Id}를 무사히 클리어했습니다! 남은 HP: {m_CurrentHP}", CDLogType.Gameplay);
    }

    private void SimulateRoom(int _roomIdx)
    {
        StringBuilder log = new StringBuilder();
        log.Append($"[{_roomIdx}번 방] ");

        // 1. 갈림길 체크
        if (Random.value < m_DungeonData.BranchChance)
        {
            log.Append("🛣️ 갈림길 발견! ");
            // INT가 높으면 더 좋은 길을 찾을 확률 증가 (로그 연출용)
            if (m_TotalINT > 15f) log.Append("(INT 보너스: 지름길 발견!) ");
        }

        // 2. 이벤트 vs 일반 전투 결정
        if (Random.value < m_DungeonData.EventChance)
        {
            // 이벤트 발생 (Lucky vs Unlucky)
            // LUK이 높을수록 Lucky 확률 증가
            float luckyProb = 0.7f + (m_TotalLUK * 0.01f);
            if (Random.value < luckyProb)
            {
                HandleLuckyEvent(log);
            }
            else
            {
                HandleUnluckyEvent(log);
            }
        }
        else
        {
            // 일반 전투
            HandleNormalCombat(log);
        }

        CDLogger.Log(log.ToString(), CDLogType.Gameplay);
    }

    private void HandleNormalCombat(StringBuilder _log)
    {
        _log.Append("⚔️ 몬스터 조우! ");
        
        // 전투 공식: (STR + AGI + INT/2) vs 난이도
        float difficulty = 15f; 
        float combatPower = m_TotalSTR + (m_TotalAGI * 0.5f) + (m_TotalINT * 0.3f);
        
        // 크리티컬 체크 (LUK)
        bool isCrit = Random.value < (m_TotalLUK * 0.05f);
        if (isCrit)
        {
            combatPower *= 1.5f;
            _log.Append("💥 크리티컬 히트! ");
        }

        float damage = Mathf.Max(5, difficulty * 10 - (m_TotalEND * 2f));
        
        if (combatPower > difficulty)
        {
            _log.Append("전투조의 활약으로 승리했습니다!");
        }
        else
        {
            m_CurrentHP -= damage;
            _log.Append($"고전 끝에 승리했지만 파티가 {damage:F1}의 피해를 입었습니다.");
        }
    }

    private void HandleLuckyEvent(StringBuilder _log)
    {
        _log.Append("💎 보물상자 발견! ");
        
        // LUK과 INT가 높을수록 보상 증가
        if (m_TotalLUK + m_TotalINT > 20f)
        {
            _log.Append("수집조의 예리한 감각으로 희귀 유물을 찾아냈습니다!");
        }
        else
        {
            _log.Append("기본적인 보급품을 획득했습니다.");
        }

        // STR이 높으면 더 많이 들고 올 수 있음 (로그 연출)
        if (m_TotalSTR > 15f) _log.Append(" (STR 보너스: 추가 전리품 획득)");
    }

    private void HandleUnluckyEvent(StringBuilder _log)
    {
        _log.Append("⚠️ 함정 발동! ");
        
        // AGI와 INT로 함정 감지 및 회피
        if (m_TotalAGI + m_TotalINT > 20f)
        {
            _log.Append("함정을 미리 감지하고 안전하게 우회했습니다.");
        }
        else
        {
            // END로 데미지 경감
            float damage = Mathf.Max(10, 30f - (m_TotalEND * 1.5f));
            m_CurrentHP -= damage;
            _log.Append($"함정에 빠져 파티 HP가 {damage:F1} 감소했습니다.");
        }
    }
}
