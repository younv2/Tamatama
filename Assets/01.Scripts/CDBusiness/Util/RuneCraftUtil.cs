using UnityEngine;
using CD.Core;
using System.Collections.Generic;

/// <summary>
/// 룬 생성 및 강화(대장장이) 로직 유틸리티
/// </summary>
public static class RuneCraftUtil
{
    /// <summary>
    /// 대장장이를 통한 보너스 슬롯 개방 시도
    /// </summary>
    public static bool TryUnlockBonusSlot(RuneInventoryItemData _rune)
    {
        if (_rune.IsLocked)
        {
            CDLogger.LogWarning("이 룬은 이미 강화가 동결되었습니다.");
            return false;
        }

        var runeData = DataManager.Instance.GameData.RuneSettingData;
        var unlockSteps = runeData.GetUnlockSteps();
        int nextStepIdx = _rune.UnlockedBonusSlots;

        if (nextStepIdx >= unlockSteps.Count)
        {
            CDLogger.LogWarning("더 이상 개방할 수 있는 보너스 슬롯이 없습니다.");
            return false;
        }

        var stepConfig = unlockSteps[nextStepIdx];

        // 1. 비용 체크 및 소모
        if (!PlayerInventoryUtil.UseItem(stepConfig.CostId, (int)stepConfig.Amount))
        {
            CDLogger.LogWarning($"재화가 부족합니다: {stepConfig.CostId} (필요: {stepConfig.Amount})");
            return false;
        }

        // 2. 확률 체크
        if (Random.value <= stepConfig.Prob)
        {
            // 성공: 보너스 슬롯 추가 및 새로운 부옵션 부여
            _rune.UnlockedBonusSlots++;
            AddRandomSubStat(_rune);
            CDLogger.Log($"룬 보너스 슬롯 개방 성공! (현재 추가 슬롯: {_rune.UnlockedBonusSlots})", CDLogType.Gameplay);
            return true;
        }
        else
        {
            // 실패: 강화 동결 (IsLocked = true)
            _rune.IsLocked = true;
            CDLogger.Log("룬 보너스 슬롯 개방 실패... 강화가 동결되었습니다.", CDLogType.Gameplay);
            return false;
        }
    }

    /// <summary>
    /// 룬에 랜덤 부옵션 하나 추가
    /// </summary>
    private static void AddRandomSubStat(RuneInventoryItemData _rune)
    {
        // TODO: RuneOptionPool 시트 데이터 기반 랜덤 추출 로직 구현 예정
        _rune.SubStats.Add(new StatModifier 
        { 
            StatType = StatType.ATK_Phys, 
            Value = 5f, 
            IsPercent = false 
        });
    }

    /// <summary>
    /// 새로운 룬 생성 (등급에 따라 옵션 개수 차등)
    /// </summary>
    public static RuneInventoryItemData GenerateNewRune(string _id, ItemGrade _grade)
    {
        var runeData = DataManager.Instance.GameData.RuneSettingData;
        var initialCounts = runeData.GetConfig<Dictionary<ItemGrade, int>>("InitialCounts");

        var rune = new RuneInventoryItemData
        {
            Id = _id,
            Grade = _grade,
            Level = 0,
            UnlockedBonusSlots = 0,
            IsLocked = false
        };

        // 시트 설정에서 등급별 초기 개수 가져오기 (없으면 기본 1개)
        int initialCount = 1;
        if (initialCounts != null && initialCounts.TryGetValue(_grade, out int count))
        {
            initialCount = count;
        }

        for (int i = 0; i < initialCount; i++)
        {
            AddRandomSubStat(rune);
        }

        return rune;
    }
}
