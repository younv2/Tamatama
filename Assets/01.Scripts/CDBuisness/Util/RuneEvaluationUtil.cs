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
    /// 대장장이 타마의 도움을 받아 강화를 시도합니다.
    /// </summary>
    public static void TrySelfEnhanceRune(TamaObject _requesterObj, TamaObject _blacksmithObj)
    {
        if (_requesterObj == null || _blacksmithObj == null) return;

        var requester = _requesterObj.Data;
        var blacksmith = _blacksmithObj.Data;

        // 1. 내가 가진 룬 중 가장 잠재력 높은 룬 찾기
        var allMyRunes = requester.EquippedRunes.Values.ToList();
        allMyRunes.AddRange(requester.Inventory.OfType<RuneInventoryItemData>());
        
        var targetRune = allMyRunes
            .Where(r => !r.IsLocked && r.SubStats.Count < 6)
            .OrderByDescending(r => EvaluatePotential(requester, r))
            .FirstOrDefault();

        if (targetRune == null) return;

        // 2. 비용 및 확률 계산 (대장장이 수준 반영)
        var runeData = DataManager.Instance.GameData.RuneSettingData;
        var unlockSteps = runeData.GetUnlockSteps();
        int nextStepIdx = targetRune.UnlockedBonusSlots;
        if (nextStepIdx >= unlockSteps.Count) return;

        var stepConfig = unlockSteps[nextStepIdx];
        
        // 대장장이 레벨에 따른 가중치 (예: 레벨당 5% 확률 증가, 1000골드 추가 수수료)
        float successBonus = (blacksmith.JobLevel - 1) * 0.05f;
        long serviceFee = (blacksmith.JobLevel - 1) * 1000;
        long totalCost = stepConfig.Amount + serviceFee;

        // [판단] 자금 여유 체크
        if (requester.Gold < totalCost * 2) return;

        // 3. 결제 및 실행
        if (requester.PayGold(totalCost))
        {
            // 수수료는 대장장이에게 지급 (경제 순환)
            if (serviceFee > 0) blacksmith.AddGold(serviceFee);

            float finalProb = Mathf.Clamp(stepConfig.Prob + successBonus, 0, 0.95f); // 최대 95%

            if (UnityEngine.Random.value <= finalProb)
            {
                targetRune.UnlockedBonusSlots++;
                AddRandomSubStatToRune(targetRune);
                requester.RefreshDerivedStats();
                _requesterObj.ShowBubbleText("역시 장인의 솜씨야! 성공!");
                _blacksmithObj.ShowBubbleText("이 정도쯤이야, 식은 죽 먹기지.");
            }
            else
            {
                targetRune.IsLocked = true;
                _requesterObj.ShowBubbleText("돈만 날렸잖아! 이게 뭐야!");
                _blacksmithObj.ShowBubbleText("미안하구만... 운이 없었어.");
            }
        }
    }

    private static void AddRandomSubStatToRune(RuneInventoryItemData _rune)
    {
        _rune.SubStats.Add(new() 
        { 
            StatType = (StatType)UnityEngine.Random.Range((int)StatType.STR, (int)StatType.WeightCapacity), 
            Value = UnityEngine.Random.Range(1, 10), 
            IsPercent = UnityEngine.Random.value > 0.5f 
        });
    }

    /// <summary>
    /// 가방 속의 가치 없는 룬(Locked이면서 점수 낮음 등)을 정리하여 시장에 판매합니다.
    /// </summary>
    public static void CleanUpTrashRunes(TamaData _tama)
    {
        if (_tama == null || _tama.Inventory.Count == 0) return;

        // 판매할 룬 리스트 추출 (장착 중이지 않은 룬만 대상)
        var trashRunes = _tama.Inventory
            .OfType<RuneInventoryItemData>()
            .Where(r => {
                // 판단 기준: 강화 동결(Locked)인데 점수가 매우 낮거나(10점 미만), 
                // 빈 슬롯이 없는 최하위 등급(F) 등
                float score = EvaluateRune(_tama, r);
                bool isLockedTrash = r.IsLocked && score < 15f;
                bool isWeakRune = r.Grade == ItemGrade.F && score < 5f;
                return isLockedTrash || isWeakRune;
            })
            .ToList();

        if (trashRunes.Count == 0) return;

        foreach (var rune in trashRunes)
        {
            // 임시 판매 가격 계산 (강화 횟수나 등급에 비례)
            long sellPrice = (int)rune.Grade * 500 + 100;
            
            _tama.Inventory.Remove(rune);
            _tama.AddGold(sellPrice);
            
            CDLogger.Log($"{_tama.Name}이(가) 가치가 낮은 룬({rune.Id}, 점수: {EvaluateRune(_tama, rune):F1})을 시장에 {sellPrice}골드에 판매했습니다.", CDLogType.Gameplay);
        }
    }
}
