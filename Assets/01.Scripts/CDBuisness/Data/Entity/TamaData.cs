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

[Serializable]
public enum StatType
{
    STR,
    AGI,
    INT,
    LUK,
    VIT,
    END
}

[Serializable]
public enum StatGrade
{
    F = 0,
    E,
    D,
    C,
    B,
    A,
    S,
    SS,
    SSS,
    MaxGrade
}

[Serializable]
public enum RaceType
{
    None = 0,
    Human,
    Devil,
    Golem,
    ALL = 99
}

[Serializable]
public enum VisualPartType
{
    None = 0,
    BaseBody,
    Eyes,
    Hair,
    Mouth,
    Horns,
    Wings,
    Clothes,
    Accessory,
    Aura
}

// 16가지 성격 조합을 Enum으로 정의 (B/C, S/T, L/I, O/P)
public enum PersonalityType
{
    BSLO, BSLP, BSIO, BSIP,
    BTLO, BTLP, BTIO, BTIP,
    CSLO, CSLP, CSIO, CSIP,
    CTLO, CTLP, CTIO, CTIP
}

public static class PersonalityExtensions
{
    public static string GetKoreanName(this PersonalityType type)
    {
        return type switch
        {
            PersonalityType.BSLO => "당당한 리더",
            PersonalityType.BSLP => "냉철한 전략가",
            PersonalityType.BSIO => "거침없는 개척자",
            PersonalityType.BSIP => "고독한 완벽주의자",
            PersonalityType.BTLO => "열정적인 활동가",
            PersonalityType.BTLP => "신중한 중재자",
            PersonalityType.BTIO => "묵직한 장인",
            PersonalityType.BTIP => "날카로운 분석가",
            PersonalityType.CSLO => "다정한 사교가",
            PersonalityType.CSLP => "사려 깊은 조언자",
            PersonalityType.CSIO => "호기심 많은 탐구가",
            PersonalityType.CSIP => "조용한 사색가",
            PersonalityType.CTLO => "온화한 평화주의자",
            PersonalityType.CTLP => "듬직한 동반자",
            PersonalityType.CTIO => "차분한 관찰자",
            PersonalityType.CTIP => "신비로운 은둔자",
            _ => "알 수 없음"
        };
    }
}

[Serializable]
public class TendencyData
{
    public float Boldness = 50f;    // B (Bold) <-> C (Cautious)
    public float Efficiency = 50f;  // S (Smart/Strategic) <-> T (Tough/Technical)
    public float Sociability = 50f; // L (Social) <-> I (Independent)
    public float Mindset = 50f;     // O (Optimistic) <-> P (Pessimistic)

    public void UpdateValue(string _axis, float _amount)
    {
        switch (_axis)
        {
            case "Boldness": Boldness = Mathf.Clamp(Boldness + _amount, 0, 100); break;
            case "Efficiency": Efficiency = Mathf.Clamp(Efficiency + _amount, 0, 100); break;
            case "Sociability": Sociability = Mathf.Clamp(Sociability + _amount, 0, 100); break;
            case "Mindset": Mindset = Mathf.Clamp(Mindset + _amount, 0, 100); break;
        }
    }

    public PersonalityType GetPersonalityType()
    {
        string code = "";
        code += (Boldness >= 50) ? "B" : "C";
        code += (Efficiency >= 50) ? "S" : "T";
        code += (Sociability >= 50) ? "L" : "I";
        code += (Mindset >= 50) ? "O" : "P";

        if (Enum.TryParse(code, out PersonalityType type))
        {
            return type;
        }
        return PersonalityType.BSLO;
    }
}

[Serializable]
public class TamaData
{
    public string TamaId;
    public string Name;
    public RaceType RaceType;

    public StatData Stats = new();
    public TendencyData Tendency = new();
    public AptitudeType Aptitude;
    public StatGrade OverallGrade;

    public List<string> FixedSkills = new();
    public List<string> RandomSkills = new();
    public List<string> ElectiveSkills = new(); 

    public string BaseBodyId;
    public Dictionary<VisualPartType, string> VisualDNA = new(); // Category Enum, PartId

    public float Stress; 
    public int Level = 1;
    public float Exp;

    // 편의용 스탯 접근 프로퍼티 (시뮬레이터 등에서 사용)
    public float STR => Stats[StatType.STR].Value;
    public float AGI => Stats[StatType.AGI].Value;
    public float INT => Stats[StatType.INT].Value;
    public float LUK => Stats[StatType.LUK].Value;
    public float VIT => Stats[StatType.VIT].Value;
    public float END => Stats[StatType.END].Value;

    public TamaData()
    {
        TamaId = Guid.NewGuid().ToString();
    }
}

[Serializable]
public class StatData
{
    // JSON 직렬화를 위해 Dictionary 대신 리스트나 명시적 필드를 고려할 수 있으나,
    // 여기서는 로직 편의를 위해 AllStats 딕셔너리를 사용합니다.
    // 실무에서는 [SerializeField]가 가능한 구조로 보완이 필요할 수 있습니다.
    public Dictionary<StatType, Stat> AllStats = new();

    public Stat this[StatType type]
    {
        get
        {
            if (!AllStats.ContainsKey(type)) AllStats[type] = new Stat();
            return AllStats[type];
        }
        set => AllStats[type] = value;
    }
}

[Serializable]
public class Stat
{
    public StatGrade Grade; 
    public float Value; 
}
