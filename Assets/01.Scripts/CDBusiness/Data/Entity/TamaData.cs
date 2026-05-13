using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Linq;
using System.ComponentModel;

[Serializable]
public class TendencyData
{
    public float Integrity = 50f; // 규율성 (High: 준법/정석, Low: 편법/횡령)
    public float Audacity = 50f;  // 도전성 (High: 과감/도전, Low: 신중/안전)

    public string GetPersonalityCode()
    {
        string code = "";
        code += (Integrity >= 50) ? "I" : "D"; // Integrity vs Deviance
        code += (Audacity >= 50) ? "A" : "S";  // Audacity vs Safety
        return code;
    }
}

[Serializable]
public class TamaData
{
    public string TamaId;
    public string Name;
    public RaceType RaceType;

    // --- [저장 데이터] ---
    public Dictionary<StatType, StatGrade> CoreGenes = new Dictionary<StatType, StatGrade>();
    
    // 필드명을 원래대로 복구하여 기존 세이브 데이터와의 호환성을 유지합니다.
    public float CurrentHP;
    public float CurrentEnergy;
    public float CurrentStress;

    [JsonIgnore] public Dictionary<StatType, StatBase> AllStats = new Dictionary<StatType, StatBase>();

    public TendencyData Tendency = new TendencyData();
    public AptitudeType Aptitude;
    public StatGrade OverallGrade;

    public List<string> FixedSkills = new List<string>();
    public List<string> RandomSkills = new List<string>();
    public List<string> ElectiveSkills = new List<string>();

    [DefaultValue(JobType.Novice)] public JobType JobType = JobType.Novice;
    [JsonIgnore] public string JobId => JobType.ToString();
    
    [JsonIgnore] public JobSettingDataElement JobData 
    {
        get
        {
            if (DataManager.Instance == null) return null;
            return DataManager.Instance.GameData.JobSettingData.JobDataDic.GetValueOrDefault(JobId);
        }
    }
    [DefaultValue(1)] public int JobLevel = 1;
    [DefaultValue(0f)] public float JobExp = 0;

    public string BaseBodyId;
    public Dictionary<VisualPartType, string> VisualDNA = new Dictionary<VisualPartType, string>();

    [DefaultValue(1)] public int Level = 1;
    [DefaultValue(0f)] public float Exp;

    [DefaultValue(0)] public long Gold;

    [JsonIgnore] public Action<long> OnGoldChanged;

    public void AddGold(long _amount)
    {
        Gold += _amount;
        OnGoldChanged?.Invoke(_amount);
        CDLogger.Log($"{Name}의 골드 변경: +{_amount} (현재: {Gold})", CDLogType.Gameplay);
    }

    /// <summary>
    /// 골드 지불 처리. 
    /// _receiver가 있으면 거래로 간주하여 수수료를 떼고 전달하며, 없으면 단순 소모(시설 이용 등)로 처리합니다.
    /// </summary>
    public bool PayGold(long _amount, TamaData _receiver = null)
    {
        if (Gold < _amount)
        {
            CDLogger.Log($"{Name}의 골드가 부족합니다! (필요: {_amount}, 보유: {Gold})", CDLogType.Gameplay);
            return false;
        }

        Gold -= _amount;
        OnGoldChanged?.Invoke(-_amount);

        if (_receiver != null)
        {
            // [거래] 타마 간 거래 시 수수료 발생
            float feeRate = EconomySystem.TransactionFeeRate; 
            long fee = (long)(_amount * feeRate);
            long finalAmount = _amount - fee;

            _receiver.AddGold(finalAmount);
            
            // 영주(유저)에게 수수료 지급
            DataManager.Instance.PlayerData.AddGold(fee);
            CDLogger.Log($"{Name}이(가) {_receiver.Name}에게 {_amount}골드 지불 (수수료 {fee} 제외 {finalAmount} 전달)", CDLogType.Gameplay);
        }
        else
        {
            // [소모] 시설 이용료 등은 전액 유저에게 귀속 (기획에 따라 변경 가능)
            DataManager.Instance.PlayerData.AddGold(_amount);
            CDLogger.Log($"{Name}이(가) 시설 이용료 등으로 {_amount}골드 지불", CDLogType.Gameplay);
        }

        return true;
    }

    // --- [룬 장착 데이터] ---
    public List<BaseInventoryItemData> Inventory = new List<BaseInventoryItemData>();
    public Dictionary<RuneShape, RuneInventoryItemData> EquippedRunes = new Dictionary<RuneShape, RuneInventoryItemData>();

    [JsonIgnore] private Dictionary<RuneSetType, int> m_ActiveSetCounts = new();

    public void EquipRune(RuneInventoryItemData _rune)
    {
        if (_rune == null) return;
        
        // 해당 모양 슬롯에 장착
        EquippedRunes[_rune.Shape] = _rune;
        RefreshDerivedStats();
        
        CDLogger.Log($"{Name}이(가) {_rune.Shape} 슬롯에 룬을 장착했습니다.", CDLogType.Gameplay);
    }

    public void UnEquipRune(RuneShape _shape)
    {
        if (EquippedRunes.Remove(_shape))
        {
            RefreshDerivedStats();
            CDLogger.Log($"{Name}이(가) {_shape} 슬롯의 룬을 해제했습니다.", CDLogType.Gameplay);
        }
    }

    private void UpdateSetBonuses()
    {
        m_ActiveSetCounts.Clear();
        foreach (var rune in EquippedRunes.Values)
        {
            if (rune.SetType == RuneSetType.None) continue;
            
            if (!m_ActiveSetCounts.ContainsKey(rune.SetType))
                m_ActiveSetCounts[rune.SetType] = 0;
            
            m_ActiveSetCounts[rune.SetType]++;
        }
    }

    public float GetRuneStatBonus(StatType _type)
    {
        float bonus = 0;

        // 1. 개별 룬 옵션 합산 (부옵션만 존재)
        foreach (var rune in EquippedRunes.Values)
        {
            foreach (var sub in rune.SubStats)
            {
                if (sub.StatType == _type) bonus += sub.Value;
            }
        }

        // 2. 세트 보너스 합산 (기획에 따라 별도 테이블로 관리 권장, 여기선 하드코딩 예시)
        foreach (var set in m_ActiveSetCounts)
        {
            bonus += GetSetBonusValue(set.Key, set.Value, _type);
        }

        return bonus;
    }

    private float GetSetBonusValue(RuneSetType _set, int _count, StatType _stat)
    {
        var runeData = DataManager.Instance.GameData.RuneSettingData;
        var effects = runeData.GetSetEffects(_set);
        
        float totalValue = 0;
        foreach (var effect in effects)
        {
            if (effect.Stat == _stat && _count >= effect.Count)
            {
                // 기획에 따라 합산할지, 가장 높은 단계만 적용할지 결정 (여기서는 중첩 적용 예시)
                // 만약 0.1(10%) 같은 소수점이면 베이스 값에 곱해서 반환
                if (effect.Value < 1.0f)
                {
                    totalValue += GetStat(_stat).BaseValue * effect.Value;
                }
                else
                {
                    totalValue += effect.Value;
                }
            }
        }
        
        return totalValue;
    }

    // 편의용 스탯 접근 프로퍼티
    [JsonIgnore] public float STR => GetStatValue(StatType.STR);
    [JsonIgnore] public float AGI => GetStatValue(StatType.AGI);
    [JsonIgnore] public float INT => GetStatValue(StatType.INT);
    [JsonIgnore] public float LUK => GetStatValue(StatType.LUK);
    [JsonIgnore] public float VIT => GetStatValue(StatType.VIT);
    [JsonIgnore] public float END => GetStatValue(StatType.END);

    [JsonIgnore] public StatBase HP => GetStat(StatType.HP);
    [JsonIgnore] public StatBase Energy => GetStat(StatType.Energy);

    // 인벤토리 편의 프로퍼티
    [JsonIgnore]
    public float CurrentWeight
    {
        get
        {
            float total = 0;
            var itemDic = DataManager.Instance.GameData.ItemSettingData.ItemDataDic;
            foreach (var item in Inventory)
            {
                if (itemDic.TryGetValue(item.Id, out var meta))
                {
                    total += meta.Weight * item.Count;
                }
            }
            return total;
        }
    }

    [JsonIgnore] public float WeightCapacity => GetStatValue(StatType.WeightCapacity);

    public TamaData()
    {
        TamaId = Guid.NewGuid().ToString();
    }

    [OnSerializing]
    internal void OnSerializingMethod(StreamingContext context)
    {
        CoreGenes.Clear();
        StatType[] coreTypes = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        foreach (var type in coreTypes)
        {
            var stat = GetStat(type);
            CoreGenes[type] = stat.Grade;
        }

        CurrentHP = GetStat(StatType.HP).CurrentValue;
        CurrentEnergy = GetStat(StatType.Energy).CurrentValue;
        CurrentStress = GetStat(StatType.Stress).CurrentValue;
    }

    [OnDeserialized]
    internal void OnDeserializedMethod(StreamingContext context)
    {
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

        // 1. 유전자로부터 주스탯 복구
        foreach (var gene in CoreGenes)
        {
            var stat = GetStat(gene.Key);
            stat.Grade = gene.Value;

            if (gradeDic.TryGetValue(gene.Value.ToString(), out var gradeInfo))
            {
                stat.BaseValue = raceData.GetBaseStat(gene.Key) * gradeInfo.InitialMultiplier;
            }
        }

        // 2. 파생 스탯 재계산 (반드시 현재치 할당 전에 수행!)
        RefreshDerivedStats();

        // 3. 소모성 현재치 복구
        GetStat(StatType.HP).CurrentValue = CurrentHP;
        GetStat(StatType.Energy).CurrentValue = CurrentEnergy;
        GetStat(StatType.Stress).CurrentValue = CurrentStress;
        
        // 보정: 에너지가 비정상적으로 낮으면 채워줌
        if (GetStat(StatType.Energy).MaxValue > 0 && CurrentEnergy <= 0.1f)
        {
             GetStat(StatType.Energy).Refresh(true); 
        }
    }

    public StatBase GetStat(StatType _type)
    {
        if (!AllStats.ContainsKey(_type)) AllStats[_type] = new StatBase(_type);
        return AllStats[_type];
    }

    public float GetStatValue(StatType _type) => GetStat(_type).MaxValue;

    public void RefreshDerivedStats()
    {
        // 0. 세트 보너스 사전 계산
        UpdateSetBonuses();

        float str = STR, agi = AGI, _int = INT, luk = LUK, vit = VIT, end = END;

        // 기초 스탯 계산
        float hpBase = (vit * 20) + (end * 10);
        float energyBase = (vit * 2) + end;
        float atkPhysBase = str * 5;
        // ... (나머지 기초 로직)

        // 1. 기초값 할당 + 룬 보너스 합산
        GetStat(StatType.HP).BaseValue = hpBase + GetRuneStatBonus(StatType.HP);
        GetStat(StatType.Energy).BaseValue = energyBase + GetRuneStatBonus(StatType.Energy);
        GetStat(StatType.Stress).BaseValue = 100f + GetRuneStatBonus(StatType.Stress);
        
        GetStat(StatType.ATK_Phys).BaseValue = atkPhysBase + GetRuneStatBonus(StatType.ATK_Phys);
        GetStat(StatType.DEF_Phys).BaseValue = (end * 3) + GetRuneStatBonus(StatType.DEF_Phys);

        GetStat(StatType.ATK_Mag).BaseValue = (_int * 5) + GetRuneStatBonus(StatType.ATK_Mag);
        GetStat(StatType.DEF_Mag).BaseValue = (_int * 2) + GetRuneStatBonus(StatType.DEF_Mag);
        GetStat(StatType.Crit_Rate).BaseValue = (luk * 0.1f) + GetRuneStatBonus(StatType.Crit_Rate);
        GetStat(StatType.Crit_Dmg).BaseValue = 1.5f + (luk * 0.01f) + GetRuneStatBonus(StatType.Crit_Dmg);
        GetStat(StatType.MoveSpeed).BaseValue = 100f + (agi * 0.5f) + GetRuneStatBonus(StatType.MoveSpeed);
        GetStat(StatType.ActionSpeed).BaseValue = 1.0f + (agi * 0.01f) + GetRuneStatBonus(StatType.ActionSpeed);
        
        // 무게 제한 계산
        float baseWeightCap = 50f + (str * 2) + GetRuneStatBonus(StatType.WeightCapacity);
        if (DataManager.Instance != null && DataManager.Instance.GameData.JobSettingData.JobDataDic.TryGetValue(JobId, out var jobData))
        {
            baseWeightCap += jobData.GetBonus("WeightCapacity");
            // 추가로 계수(Multiplier) 형태의 보너스도 있다면 적용 가능
            float mult = jobData.GetBonus("WeightMultiplier");
            if (mult > 0) baseWeightCap *= mult;
        }
        GetStat(StatType.WeightCapacity).BaseValue = baseWeightCap;

        GetStat(StatType.SearchRange).BaseValue = 5f + (_int * 0.1f);
    }

    /// <summary>
    /// 시간 경과에 따른 스탯 변화 처리
    /// </summary>
    /// <param name="_deltaTime">경과 시간(초)</param>
    /// <param name="_isWorking">현재 업무/던전 수행 중인지 여부</param>
    public void UpdateStatsOverTime(float _deltaTime, bool _isWorking)
    {
        var energyStat = GetStat(StatType.Energy);
        var stressStat = GetStat(StatType.Stress);

        // 1. 에너지 소모
        float energyDecayRate = _isWorking ? 1.0f : 0.05f; // 업무 중이면 20배 빠르게 소모
        energyStat.CurrentValue -= energyDecayRate * _deltaTime;

        // 2. 스트레스 변화
        if (_isWorking)
        {
            // 업무 스트레스 (도전성(Audacity)이 낮고 신중할수록 업무 스트레스를 덜 받음)
            float stressIncrease = (Tendency.Audacity / 100f) * 0.5f;
            stressStat.CurrentValue += stressIncrease * _deltaTime;
        }
        else
        {
            // 방황/휴식 중 스트레스 자연 회복 (규율성(Integrity)이 높을수록 안정감을 느껴 회복 빠름)
            float stressRecovery = (Tendency.Integrity / 100f) * 0.2f;
            stressStat.CurrentValue -= stressRecovery * _deltaTime;
        }

        // 3. 에너지 부족에 따른 패널티
        if (energyStat.Ratio < 0.1f)
        {
            stressStat.CurrentValue += 1.0f * _deltaTime; // 배고프면 스트레스 급증
        }

        // 범위 보정
        energyStat.CurrentValue = Mathf.Clamp(energyStat.CurrentValue, 0, energyStat.MaxValue);
        stressStat.CurrentValue = Mathf.Clamp(stressStat.CurrentValue, 0, stressStat.MaxValue);
    }

    /// <summary>
    /// 현재 상태(규율성, 스트레스)에 기반한 탈선(편법) 확률 계산
    /// </summary>
    public float GetDevianceProbability()
    {
        // 기본 탈선 확률 (규율성(Integrity)이 낮을수록 높음)
        float baseProb = (100f - Tendency.Integrity); 
        
        // 스트레스 가중치 (스트레스가 50% 이상일 때부터 급격히 증가)
        float stressFactor = Mathf.Max(0, GetStat(StatType.Stress).Ratio - 0.5f) * 2f;
        
        // 최종 확률 (0~100 사이)
        return Mathf.Clamp(baseProb + (stressFactor * 30f), 0, 100f);
    }

    /// <summary>
    /// 시설 이용 시 가장 적절한 서비스 메뉴를 선택합니다.
    /// </summary>
    public BuildingServiceElement SelectBestService(BuildingSettingDataElement _building)
    {
        if (_building.Services == null || _building.Services.Count == 0) return null;

        // 1. 자신의 레벨에 맞는 추천 서비스 찾기
        var availableServices = _building.Services.OrderBy(s => s.TargetLevel).ToList();
        BuildingServiceElement selected = availableServices[0]; // 기본은 가장 싼 것

        // 2. 성향에 따른 선택
        bool isLowIntegrity = Tendency.Integrity < 40;
        bool isHighStress = GetStat(StatType.Stress).Ratio > 0.7f;

        foreach (var service in availableServices)
        {
            // 권장 레벨이 자신의 레벨보다 너무 높지 않은 것 중 최대치 선택
            if (service.TargetLevel <= Level + 5)
            {
                selected = service;
            }
        }

        // [횡령/돌발] 규율성이 낮고 스트레스가 높으면, 자신의 수준보다 높은 비싼 서비스를 영주 돈으로 이용 시도
        if (isLowIntegrity && isHighStress)
        {
            var luxury = availableServices.Last();
            if (luxury != selected)
            {
                CDLogger.Log($"{Name}: \"에이, 스트레스 받는데 그냥 비싼 거 먹자! (영주님이 모르겠지?)\"", CDLogType.Gameplay);
                return luxury;
            }
        }

        return selected;
    }

    /// <summary>
    /// 서비스 이용 효율을 계산합니다. (타마 레벨 vs 권장 레벨)
    /// </summary>
    public float GetServiceEfficiency(BuildingServiceElement _service)
    {
        if (_service == null) return 1.0f;

        int levelDiff = Level - _service.TargetLevel;

        // 1. 타마 레벨이 권장 레벨보다 너무 높으면 효율 급감 (싸구려 취급)
        if (levelDiff > 10) return 0.2f;
        if (levelDiff > 5) return 0.5f;

        // 2. 타마 레벨이 권장 레벨보다 낮으면 효과는 좋지만 비용 대비 과함 (100% 효과는 봄)
        return 1.0f;
    }

    /// <summary>
    /// 인벤토리에 아이템 추가 시도
    /// </summary>
    public bool AddItem(BaseInventoryItemData _item)
    {
        var itemDic = DataManager.Instance.GameData.ItemSettingData.ItemDataDic;
        if (!itemDic.TryGetValue(_item.Id, out var meta)) return false;

        float weightToAdd = meta.Weight * _item.Count;
        if (CurrentWeight + weightToAdd > WeightCapacity)
        {
            CDLogger.Log($"{Name}의 가방이 너무 무겁습니다! ({CurrentWeight + weightToAdd}/{WeightCapacity})", CDLogType.Gameplay);
            return false;
        }

        // 기존 스택 확인 (단순화: 일단 리스트에 추가)
        var existing = Inventory.FirstOrDefault(x => x.Id == _item.Id && x.Grade == _item.Grade);
        if (existing != null)
        {
            existing.Count += _item.Count;
        }
        else
        {
            Inventory.Add(_item);
        }

        CDLogger.Log($"{Name}이(가) {_item.Id} x{_item.Count}를 가방에 넣었습니다.", CDLogType.Gameplay);
        return true;
    }
}
