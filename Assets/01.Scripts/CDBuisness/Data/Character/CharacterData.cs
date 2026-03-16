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
    public IndividualStat STR = new();
    public IndividualStat AGI = new();
    public IndividualStat INT = new();
    public IndividualStat LUK = new();
    public IndividualStat STA = new();
    public IndividualStat END = new();
}

[Serializable]
public class IndividualStat
{
    public StatGrade Grade; 
    public float Value; 
}
