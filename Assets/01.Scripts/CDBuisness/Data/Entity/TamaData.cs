using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Linq;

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
    None = 0,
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
    None = 0,
    Body,       // 피부 (기본 몸체)
    Eyes,       // 눈
    Hair,       // 머리카락
    FaceHair,   // 수염
    Helmet,     // 투구/모자
    Cloth,      // 의상 (몸통 + 팔 세트)
    Armor,      // 갑옷 (몸통 + 팔 세트)
    Pants,      // 바지 (다리 좌/우 세트)
    Back,       // 망토/날개
    Weapon      // 무기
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

/// <summary>
/// 세이브 데이터 용량 절약을 위한 핵심 유전자 정보 (등급만 저장!)
/// </summary>
[Serializable]
public struct StatGene
{
    public StatType Type;
    public StatGrade Grade;
}

[Serializable]
public class TamaData
{
    [JsonProperty] public string TamaId;
    [JsonProperty] public string Name;
    [JsonProperty] public RaceType RaceType;

    // --- [저장 데이터 슬림화] ---
    // 등급(Grade)과 소모성 현재값만 저장합니다. 수치(Value)는 로딩 시 계산됩니다.
    [JsonProperty] public List<StatGene> CoreGenes = new();
    [JsonProperty] public float CurrentHP;
    [JsonProperty] public float CurrentEnergy;
    [JsonProperty] public float CurrentStress;

    // 런타임에만 사용하는 모든 스탯 딕셔너리 (저장 제외)
    [JsonIgnore] public Dictionary<StatType, StatBase> AllStats = new();

    [JsonProperty] public TendencyData Tendency = new();
    [JsonProperty] public AptitudeType Aptitude;
    [JsonProperty] public StatGrade OverallGrade;

    [JsonProperty] public List<string> FixedSkills = new();
    [JsonProperty] public List<string> RandomSkills = new();
    [JsonProperty] public List<string> ElectiveSkills = new();

    [JsonProperty] public string JobId = "Novice";
    [JsonProperty] public int JobLevel = 1;
    [JsonProperty] public float JobExp = 0;

    [JsonProperty] public string BaseBodyId;
    [JsonProperty] public Dictionary<VisualPartType, string> VisualDNA = new();

    [JsonProperty] public int Level = 1;
    [JsonProperty] public float Exp;

    // 편의용 스탯 접근 프로퍼티 (기존 코드 호환 유지)
    [JsonIgnore] public float STR => GetStatValue(StatType.STR);
    [JsonIgnore] public float AGI => GetStatValue(StatType.AGI);
    [JsonIgnore] public float INT => GetStatValue(StatType.INT);
    [JsonIgnore] public float LUK => GetStatValue(StatType.LUK);
    [JsonIgnore] public float VIT => GetStatValue(StatType.VIT);
    [JsonIgnore] public float END => GetStatValue(StatType.END);

    // 소모성 스탯 접근 (HP, Energy 등)
    [JsonIgnore] public StatBase HP => GetStat(StatType.HP);
    [JsonIgnore] public StatBase Energy => GetStat(StatType.Energy);

    public TamaData()
    {
        TamaId = Guid.NewGuid().ToString();
    }

    /// <summary>
    /// 저장 전 필수 데이터를 Gene 리스트로 동기화
    /// </summary>
    [OnSerializing]
    internal void OnSerializingMethod(StreamingContext context)
    {
        CoreGenes.Clear();
        // 6대 주스탯의 등급만 저장
        StatType[] coreTypes = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        foreach (var type in coreTypes)
        {
            var stat = GetStat(type);
            CoreGenes.Add(new StatGene { Type = type, Grade = stat.Grade });
        }

        // 소모성 스탯 현재치 저장
        CurrentHP = GetStat(StatType.HP).CurrentValue;
        CurrentEnergy = GetStat(StatType.Energy).CurrentValue;
        CurrentStress = GetStat(StatType.Stress).CurrentValue;
    }

    /// <summary>
    /// 로드 후 Gene 데이터를 바탕으로 AllStats 복구 및 파생 스탯 계산
    /// </summary>
    [OnDeserialized]
    internal void OnDeserializedMethod(StreamingContext context)
    {
        // OnDeserialized는 타이밍이 불안정할 수 있으므로 최소한의 초기화만 수행
        // 실제 복구는 DataManager에서 명시적으로 RefreshAfterLoad()를 호출하여 처리 권장
        RefreshAfterLoad();
    }

    public void RefreshAfterLoad()
    {
        var gameData = DataManager.Instance?.GameData;
        if (gameData == null) return;

        AllStats.Clear();
        var raceData = gameData.GetRaceData(RaceType);
        var gradeDic = gameData.StatGradeSettingData.GradeDataDic;

        if (raceData == null) return;

        // 1. 유전자 데이터로부터 주스탯 수치 복구
        foreach (var gene in CoreGenes)
        {
            var stat = GetStat(gene.Type);
            stat.Grade = gene.Grade;

            if (gradeDic.TryGetValue(gene.Grade.ToString(), out var gradeInfo))
            {
                stat.BaseValue = raceData.GetBaseStat(gene.Type) * gradeInfo.InitialMultiplier;
            }
        }

        // 2. 파생 스탯 재계산 (Energy, HP 등 최대치 결정)
        RefreshDerivedStats();

        // 3. 소모성 현재치 복구 (최대치가 결정된 후 할당해야 Clamp에 안 걸림)
        GetStat(StatType.HP).CurrentValue = CurrentHP;
        GetStat(StatType.Energy).CurrentValue = CurrentEnergy;
        GetStat(StatType.Stress).CurrentValue = CurrentStress;
        
        // [수정] 만약 현재치가 0이거나 데이터가 깨졌을 경우를 대비한 보정
        // 특히 로드 직후 에너지가 0이면 아무것도 못하므로, 최소치(또는 최대치)로 보정해줌
        if (GetStat(StatType.Energy).MaxValue > 0 && CurrentEnergy <= 0)
        {
             CDLogger.Log($"[TamaData] {Name}의 에너지가 0으로 로드되어 최대치로 보정합니다.", CDLogType.Gameplay);
             GetStat(StatType.Energy).Refresh(true); 
        }

        CDLogger.Log($"[TamaData] {Name} 로드 완료 - HP: {HP.CurrentValue}/{HP.MaxValue}, Energy: {Energy.CurrentValue}/{Energy.MaxValue}", CDLogType.System);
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
        // 주스탯 값 확인을 위한 편의성
        float str = STR, agi = AGI, _int = INT, luk = LUK, vit = VIT, end = END;

        // 예시 공식 (추후 시트나 기획에 맞게 수정 가능)
        GetStat(StatType.HP).BaseValue = (vit * 20) + (end * 10);
        GetStat(StatType.Energy).BaseValue = (vit * 2) + end;
        GetStat(StatType.Stress).BaseValue = 100f; // 기본 스트레스 상한선
        
        GetStat(StatType.ATK_Phys).BaseValue = str * 5;
        GetStat(StatType.DEF_Phys).BaseValue = end * 3;

        // 기타 파생 스탯 초기화 (필요시 추가)
        GetStat(StatType.ATK_Mag).BaseValue = _int * 5;
        GetStat(StatType.DEF_Mag).BaseValue = _int * 2;
        GetStat(StatType.Crit_Rate).BaseValue = luk * 0.1f;
        GetStat(StatType.Crit_Dmg).BaseValue = 1.5f + (luk * 0.01f);
        GetStat(StatType.MoveSpeed).BaseValue = 100f + (agi * 0.5f);
        GetStat(StatType.ActionSpeed).BaseValue = 1.0f + (agi * 0.01f);
        GetStat(StatType.WeightCapacity).BaseValue = 50f + (str * 2);
        GetStat(StatType.SearchRange).BaseValue = 5f + (_int * 0.1f);

        // 로드 시점이 아닌 '최초 생성' 시점에만 HP를 가득 채워야 한다면 이 아래 로직을 HatchSystem으로 옮깁니다.
    }
}
