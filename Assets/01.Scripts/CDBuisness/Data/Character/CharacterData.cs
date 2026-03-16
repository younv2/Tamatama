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
    STA,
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
    SSS
}

[Serializable]
public enum RaceType
{
    None = 0,
    Race_Human,
    Race_Devil,
    Race_Golem,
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

// 16가지 성격 조합을 Enum으로 정의
public enum PersonalityType
{
    BSHO, BSHP, BSGO, BSGP,
    BTHO, BTHP, BTGO, BTGP,
    CSHO, CSHP, CSGO, CSGP,
    CTHO, CTHP, CTGO, CTGP
}

[Serializable]
public class TendencyData
{
    public float Boldness = 50f;    // B <-> C
    public float Efficiency = 50f;  // S <-> T
    public float Aggression = 50f;  // H <-> G
    public float Mindset = 80f;     // O <-> P

    public void UpdateValue(string _axis, float _amount)
    {
        switch (_axis)
        {
            case "Boldness": Boldness = Mathf.Clamp(Boldness + _amount, 0, 100); break;
            case "Efficiency": Efficiency = Mathf.Clamp(Efficiency + _amount, 0, 100); break;
            case "Aggression": Aggression = Mathf.Clamp(Aggression + _amount, 0, 100); break;
            case "Mindset": Mindset = Mathf.Clamp(Mindset + _amount, 0, 100); break;
        }
    }

    public PersonalityType GetPersonalityType()
    {
        string code = "";
        code += (Boldness >= 50) ? "B" : "C";
        code += (Efficiency >= 50) ? "S" : "T";
        code += (Aggression >= 50) ? "H" : "G";
        code += (Mindset >= 50) ? "O" : "P";

        return (PersonalityType)Enum.Parse(typeof(PersonalityType), code);
    }
}

[Serializable]
public class CharacterData
{
    public string CharacterId;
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

    public CharacterData()
    {
        CharacterId = Guid.NewGuid().ToString();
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
