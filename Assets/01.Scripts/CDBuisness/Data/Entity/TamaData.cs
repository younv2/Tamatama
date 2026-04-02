using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum AptitudeType
{
    Gathering,
    Combat,
    Crafting
}

[Serializable]
public enum SkillType
{
    None = 0,
    Passive,
    Active
}

/// <summary>
/// 확장된 스탯 타입 (주스탯 + 상세스탯 + 소모스탯)
/// </summary>
[Serializable]
public enum StatType
{
    // 주스탯 (Base)
    STR, AGI, INT, LUK, VIT, END,

    // 상세/파생 스탯 (Derived)
    ATK_Phys, ATK_Mag,
    DEF_Phys, DEF_Mag,
    Crit_Rate, Crit_Dmg,
    MoveSpeed, ActionSpeed,
    WeightCapacity, SearchRange,

    // 소모성 상태 스탯 (Consumable)
    HP, Energy, Stress
}

[Serializable]
public enum StatGrade
{
    F = 0, E, D, C, B, A, S, SS, SSS, MaxGrade
}

[Serializable]
public enum RaceType
{
    None = 0, Human, Devil, Golem, ALL = 99
}

[Serializable]
public enum VisualPartType
{
    None = 0, BaseBody, Eyes, Hair, Mouth, Horns, Wings, Clothes, Accessory, Aura
}

public enum PersonalityType
{
    BSLO, BSLP, BSIO, BSIP, BTLO, BTLP, BTIO, BTIP,
    CSLO, CSLP, CSIO, CSIP, CTLO, CTLP, CTIO, CTIP
}

public static class PersonalityExtensions
{
    public static string GetLocalizedName(this PersonalityType type)
    {
        return LocalizingManager.Instance.GetText("PersonalityType", type.ToString());
    }
}

[Serializable]
public class TendencyData
{
    public float Boldness = 50f;
    public float Efficiency = 50f;
    public float Sociability = 50f;
    public float Mindset = 50f;

    public PersonalityType GetPersonalityType()
    {
        string code = "";
        code += (Boldness >= 50) ? "B" : "C";
        code += (Efficiency >= 50) ? "S" : "T";
        code += (Sociability >= 50) ? "L" : "I";
        code += (Mindset >= 50) ? "O" : "P";
        return Enum.TryParse(code, out PersonalityType type) ? type : PersonalityType.BSLO;
    }
}

[Serializable]
public class TamaData
{
    public string TamaId;
    public string Name;
    public RaceType RaceType;

    // [핵심] 모든 스탯을 관리하는 단 하나의 딕셔너리
    public Dictionary<StatType, StatBase> AllStats = new();

    public TendencyData Tendency = new();
    public AptitudeType Aptitude;
    public StatGrade OverallGrade;

    public List<string> FixedSkills = new();
    public List<string> RandomSkills = new();
    public List<string> ElectiveSkills = new(); 

    public string BaseBodyId;
    public Dictionary<VisualPartType, string> VisualDNA = new();

    public int Level = 1;
    public float Exp;

    // 편의용 스탯 접근 프로퍼티 (기존 코드 호환 유지)
    public float STR => GetStatValue(StatType.STR);
    public float AGI => GetStatValue(StatType.AGI);
    public float INT => GetStatValue(StatType.INT);
    public float LUK => GetStatValue(StatType.LUK);
    public float VIT => GetStatValue(StatType.VIT);
    public float END => GetStatValue(StatType.END);

    // 소모성 스탯 접근 (HP, Energy 등)
    public StatBase HP => GetStat(StatType.HP);
    public StatBase Energy => GetStat(StatType.Energy);

    public TamaData()
    {
        TamaId = Guid.NewGuid().ToString();
    }

    public StatBase GetStat(StatType _type)
    {
        if (!AllStats.ContainsKey(_type)) AllStats[_type] = new StatBase(_type);
        return AllStats[_type];
    }

    public float GetStatValue(StatType _type) => GetStat(_type).MaxValue;

    /// <summary>
    /// 주스탯 기반으로 상세 스탯들을 재계산합니다. (기획 공식 적용 지점)
    /// </summary>
    public void RefreshDerivedStats()
    {
        // 예시 공식 (추후 시트나 기획에 맞게 수정 가능)
        GetStat(StatType.HP).BaseValue = (VIT * 20) + (END * 10);
        GetStat(StatType.Energy).BaseValue = (VIT * 2) + END;
        
        GetStat(StatType.ATK_Phys).BaseValue = STR * 5;
        GetStat(StatType.DEF_Phys).BaseValue = END * 3;

        // 소모성 스탯들의 최대치 보정 (필요시 꽉 채움)
        GetStat(StatType.HP).Refresh();
        GetStat(StatType.Energy).Refresh();
    }
}
