using CD.Core;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 룬의 가치를 평가하고 최적의 장비를 결정하는 유틸리티
/// </summary>
public static class RuneEvaluationUtil
{
    /// <summary>
    /// 특정 타마의 직업 가중치를 기준으로 룬의 현재 실질 점수를 계산합니다.
    /// </summary>
    public static float EvaluateRune(TamaData _tama, RuneInventoryItemData _rune)
    {
        if (_tama == null || _rune == null) return 0f;

        var jobData = DataManager.Instance.GameData.JobSettingData.JobDataDic.GetValueOrDefault(_tama.JobId);
        if (jobData == null) return 0f;

        float totalScore = 0f;
        foreach (var sub in _rune.SubStats)
        {
            if (jobData.RuneStatWeights.TryGetValue(sub.StatType, out float weight))
            {
                float score = sub.Value * weight;
                if (sub.IsPercent) score *= 1.2f; 
                totalScore += score;
            }
        }
        totalScore += _rune.Level * 2f;
        return totalScore;
    }

    /// <summary>
    /// 룬의 현재 점수 + 남은 슬롯의 미래 가치(잠재력)를 계산합니다.
    /// </summary>
    public static float EvaluatePotential(TamaData _tama, RuneInventoryItemData _rune)
    {
        float currentScore = EvaluateRune(_tama, _rune);
        
        // 이미 강화가 동결되었으면 잠재력은 현재 점수와 동일
        if (_rune.IsLocked) return currentScore;

        // 남은 슬롯 수 계산 (최대 6개 기준)
        int remainingSlots = 6 - _rune.SubStats.Count;
        if (remainingSlots <= 0) return currentScore;

        // 잠재력 가산: 등급이 높을수록, 빈 슬롯 하나당 기대 가중치를 높게 부여
        float gradeBonus = (int)_rune.Grade * 2.0f; // 등급당 가중치
        float potentialScore = currentScore + (remainingSlots * (5.0f + gradeBonus));

        return potentialScore;
    }

    /// <summary>
    /// 타마의 인벤토리를 검사하여 현재 장착된 룬보다 좋은 룬이 있으면 자동으로 교체합니다.
    /// </summary>
    public static void OptimizeRunes(TamaData _tama)
    {
        if (_tama == null) return;

        bool isChanged = false;
        var inventoryRunes = _tama.Inventory.OfType<RuneInventoryItemData>().ToList();

        if (inventoryRunes.Count == 0) return;

        foreach (RuneShape shape in System.Enum.GetValues(typeof(RuneShape)))
        {
            if (shape == RuneShape.None) continue;

            _tama.EquippedRunes.TryGetValue(shape, out var currentRune);
            float currentScore = EvaluateRune(_tama, currentRune);

            RuneInventoryItemData bestRune = null;
            float bestScore = currentScore;

            foreach (var candidate in inventoryRunes)
            {
                if (candidate.Shape != shape) continue;

                float candidateScore = EvaluateRune(_tama, candidate);
                if (candidateScore > bestScore)
                {
                    bestScore = candidateScore;
                    bestRune = candidate;
                }
            }

            if (bestRune != null)
            {
                if (currentRune != null)
                {
                    _tama.EquippedRunes.Remove(shape);
                    _tama.Inventory.Add(currentRune);
                }
                _tama.Inventory.Remove(bestRune);
                _tama.EquipRune(bestRune);
                isChanged = true;
            }
        }

        if (isChanged) _tama.RefreshDerivedStats();
    }

    /// <summary>
    /// 타마가 소지한 모든 룬 중 "잠재력"이 가장 높은 룬을 골라 자율 강화를 시도합니다.
    /// </summary>
    public static void TrySelfEnhanceRune(TamaData _tama)
    {
        if (_tama == null) return;

        // 1. 내가 가진 모든 룬 모으기 (장착 중 + 가방 안)
        var allMyRunes = _tama.EquippedRunes.Values.ToList();
        allMyRunes.AddRange(_tama.Inventory.OfType<RuneInventoryItemData>());

        if (allMyRunes.Count == 0) return;

        // 2. 잠재력 점수가 가장 높은 룬 찾기 (강화 불가능한 룬 제외)
        var targetRune = allMyRunes
            .Where(r => !r.IsLocked && r.SubStats.Count < 6)
            .OrderByDescending(r => EvaluatePotential(_tama, r))
            .FirstOrDefault();

        if (targetRune == null) return;

        var runeData = DataManager.Instance.GameData.RuneSettingData;
        var unlockSteps = runeData.GetUnlockSteps();
        int nextStepIdx = targetRune.UnlockedBonusSlots;
        
        if (nextStepIdx >= unlockSteps.Count) return;
        var stepConfig = unlockSteps[nextStepIdx];

        // [판단] 자금 여유 체크
        if (_tama.Gold < stepConfig.Amount * 3) return;

        // [판단] 최소 투자 가치 (잠재력 점수가 일정 수준 이상일 때만)
        if (EvaluatePotential(_tama, targetRune) < 40f) return;

        // 3. 강화 실행
        if (_tama.PayGold(stepConfig.Amount))
        {
            if (UnityEngine.Random.value <= stepConfig.Prob)
            {
                targetRune.UnlockedBonusSlots++;
                AddRandomSubStatToRune(targetRune);
                _tama.RefreshDerivedStats();
                _tama.ShowBubbleText("미래를 위한 투자! 강화 성공!");
            }
            else
            {
                targetRune.IsLocked = true;
                _tama.ShowBubbleText("하아... 내 돈... (강화 실패)");
            }
        }
    }

    private static void AddRandomSubStatToRune(RuneInventoryItemData _rune)
    {
        _rune.SubStats.Add(new StatModifier 
        { 
            StatType = (StatType)UnityEngine.Random.Range((int)StatType.STR, (int)StatType.WeightCapacity), 
            Value = UnityEngine.Random.Range(1, 10), 
            IsPercent = UnityEngine.Random.value > 0.5f 
        });
    }
}
