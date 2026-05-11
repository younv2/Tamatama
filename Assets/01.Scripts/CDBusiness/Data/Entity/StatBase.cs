using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 모든 능력치의 근간이 되는 베이스 클래스
/// 주스탯, 상세스탯, 소모성스탯(HP 등)을 모두 이 하나로 관리합니다.
/// </summary>
[Serializable]
public class StatBase
{
    public StatType Type;          // 스탯 종류
    public StatGrade Grade;        // 스탯 등급 (주로 주스탯에서 사용)
    
    public float BaseValue;        // 레벨업 등으로 성장하는 순수 기본값
    public float CurrentValue;     // HP, 기력 등 소모성 수치의 현재값

    // --- 버프 및 장비 보너스 관리를 위한 리스트 ---
    // (간단한 구현을 위해 합산 방식으로 관리)
    public float AdditiveModifier;    // 고정 더하기 보너스 (+10)
    public float MultiplicativeModifier = 1.0f; // 퍼센트 곱하기 보너스 (x1.2)

    // --- 최종 수치 계산 (최대치) ---
    public float MaxValue => (BaseValue + AdditiveModifier) * MultiplicativeModifier;

    // --- 유틸리티 프로퍼티 ---
    public float Ratio => MaxValue > 0 ? Mathf.Clamp01(CurrentValue / MaxValue) : 0;

    public StatBase(StatType _type, float _base = 0, StatGrade _grade = StatGrade.F)
    {
        Type = _type;
        BaseValue = _base;
        Grade = _grade;
        CurrentValue = _base; // 초기값은 기본값으로 설정
    }

    /// <summary>
    /// 현재 수치를 변경합니다 (데미지, 회복 등)
    /// </summary>
    public void ChangeCurrentValue(float _amount)
    {
        CurrentValue = Mathf.Clamp(CurrentValue + _amount, 0, MaxValue);
    }

    /// <summary>
    /// 최대치 변화에 따라 현재 수치를 비율에 맞게 보정하거나 꽉 채웁니다.
    /// </summary>
    public void Refresh(bool _fullFill = false)
    {
        if (_fullFill) CurrentValue = MaxValue;
        else CurrentValue = Mathf.Clamp(CurrentValue, 0, MaxValue);
    }
}
