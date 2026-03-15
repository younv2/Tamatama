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
public class CharacterData
{
    public string CharacterId;     // GUID
    public string Name;
    public string RaceId;

    public StatData Stats = new();
    public AptitudeType Aptitude;
    
    public List<string> FixedSkills = new();
    public List<string> RandomSkills = new();
    public List<string> ElectiveSkills = new(); // 후천적 획득 공간

    public string BaseBodyId;
    
    public float Stress; // 0 ~ 100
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
    public string Grade; // F ~ SSS
    public float Value;  // 최종 수치
}
