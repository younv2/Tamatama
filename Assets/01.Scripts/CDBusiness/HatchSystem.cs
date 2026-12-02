// [2026-03-15] AI로 작성됨
using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using System.Linq;

public class HatchSystem : Singleton<HatchSystem>, IInitializable
{
    private CancellationTokenSource m_Cts;
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        m_Cts = new CancellationTokenSource();
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);
        if (DataManager.Instance.PlayerData == null) return;

        CheckAllHatchingProgress();
        StartGlobalHatchUpdateLoop().Forget();
        m_IsInit = true;
        CDLogger.Log("HatchSystem 초기화 완료", CDLogType.System);
    }

    private async UniTaskVoid StartGlobalHatchUpdateLoop()
    {
        while (!m_Cts.IsCancellationRequested)
        {
            CheckAllHatchingProgress();
            await UniTask.Delay(1000, cancellationToken: m_Cts.Token);
        }
    }

    /// <summary>서버에서 알 차감·랜덤 부화 시간·슬롯 세팅</summary>
    public async UniTask<bool> StartHatchAsync(string _itemId, int _nestIdx = -1, int _eggIdx = -1)
    {
        if (string.IsNullOrEmpty(_itemId)) return false;

        bool ok = await HatchNetworkService.StartHatchAsync(_itemId, _nestIdx, _eggIdx);
        if (ok)
            CDLogger.Log($"{_itemId} 부화 시작 (서버)", CDLogType.Gameplay);
        return ok;
    }

    /// <summary>로컬 UI용 — 서버 Finish(슬롯 초기화)는 수령 클릭 시에만 호출</summary>
    public void CheckAllHatchingProgress()
    {
        if (DataManager.Instance?.PlayerData?.HatchData?.Nests == null) return;
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var now = TimeManager.Instance.GetRealTime();

        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg.State == HatchState.Hatching && now >= egg.EndTime)
                {
                    egg.State = HatchState.EndHatch;
                    EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Finished, NestIdx = i, EggIdx = j });
                }
            }
        }
    }

    public async UniTask<bool> ReduceHatchTimeByAdAsync(int _nestIdx, int _eggIdx)
    {
        return await HatchNetworkService.ReduceHatchTimeByAdAsync(_nestIdx, _eggIdx);
    }

    public async UniTask<bool> InstantHatchAsync(int _nestIdx, int _eggIdx)
    {
        return await HatchNetworkService.InstantHatchAsync(_nestIdx, _eggIdx);
    }

    public async UniTask<bool> CancelHatchAsync(int _nestIdx, int _eggIdx)
    {
        bool ok = await HatchNetworkService.CancelHatchAsync(_nestIdx, _eggIdx);
        if (ok)
        {
            CDLogger.Log($"부화 취소됨 (Nest: {_nestIdx}, Slot: {_eggIdx})", CDLogType.Gameplay);
            EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Canceled, NestIdx = _nestIdx, EggIdx = _eggIdx });
        }
        return ok;
    }

    public async UniTask ClaimHatchResultAsync(int _nestIdx, int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var egg = nests[_nestIdx].Eggs[_eggIdx];

        if (egg.State != HatchState.Hatching && egg.State != HatchState.EndHatch)
            return;

        if (egg.State == HatchState.Hatching && TimeManager.Instance.GetRealTime() < egg.EndTime)
            return;

        string itemId = egg.ItemId;
        RaceType raceType = egg.RaceType;
        double totalHatchTime = egg.TotalHatchTime;

        var playerData = DataManager.Instance.PlayerData;
        var config = DataManager.Instance.GameData.GlobalConfigSettingData;
        if (playerData.Characters.Count >= config.MaxTamaCount)
        {
            UIManager.Instance.ShowToastMessage("마을 인구수가 가득 찼습니다! (인구 제한)");
            return;
        }

        if (!await HatchNetworkService.FinishHatchAsync(_nestIdx, _eggIdx))
            return;

        var eggDetail = DataManager.Instance.GameData.GetEggDetail(itemId);
        var raceData = DataManager.Instance.GameData.GetRaceData(raceType);
        var statGrades = DataManager.Instance.GameData.StatGradeSettingData.GradeDatas;

        if (raceData == null || eggDetail == null) return;

        TamaData newChar = new TamaData();
        newChar.RaceType = raceType;
        newChar.Name = $"{raceType}_{UnityEngine.Random.Range(100, 999)}";

        var personalityData = DataManager.Instance.GameData.PersonalitySettingData.PersonalityDataDic;
        newChar.Tendency.Integrity = GetRandomPersonality(personalityData, "Integrity");
        newChar.Tendency.Audacity = GetRandomPersonality(personalityData, "Audacity");

        float gradeBonus = 1.0f;
        var progress = DataManager.Instance.PlayerData.EggEncyclopedia.GetProgress(eggDetail.Id);
        var milestone = GetCurrentMilestone(progress.DiscoveryPercent);
        if (milestone != null) gradeBonus = milestone.GradeBonus;

        StatType[] mainStats = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        foreach (StatType type in mainStats)
        {
            float baseVal = raceData.GetBaseStat(type);
            newChar.AllStats[type] = GenerateStatBase(type, baseVal, totalHatchTime, statGrades, gradeBonus);
        }

        newChar.OverallGrade = CalculateOverallGrade(newChar.AllStats);
        newChar.RefreshDerivedStats();
        newChar.HP.Refresh(true);
        newChar.Energy.Refresh(true);

        newChar.Aptitude = (AptitudeType)UnityEngine.Random.Range(0, 3);

        float rand = UnityEngine.Random.value;
        if (rand < 0.01f)
        {
            newChar.JobType = JobType.Novice;
        }
        else
        {
            var jobTypes = Enum.GetValues(typeof(JobType))
                               .Cast<JobType>()
                               .Where(j => j != JobType.None && j != JobType.Novice)
                               .ToList();

            newChar.JobType = jobTypes.Count > 0
                ? jobTypes[UnityEngine.Random.Range(0, jobTypes.Count)]
                : JobType.Novice;
        }
        CDLogger.Log($"[부화] {newChar.Name}의 직업이 {newChar.JobType}로 결정되었습니다.", CDLogType.Gameplay);

        GenerateVisualDNA(newChar, raceData, eggDetail);
        UpdateCollectionProgress(eggDetail, newChar.VisualDNA.Values.ToList());

        if (!string.IsNullOrEmpty(raceData.FixedSkill1)) newChar.FixedSkills.Add(raceData.FixedSkill1);

        var allSkills = DataManager.Instance.GameData.SkillSettingData.SkillDatas;
        var randomSkillPool = allSkills.FindAll(x => x.IsRandomGetWhenHatch);
        if (randomSkillPool.Count > 0)
        {
            var selected = randomSkillPool.OrderBy(x => UnityEngine.Random.value).Take(2);
            foreach (var s in selected) newChar.RandomSkills.Add(s.Id);
        }

        DataManager.Instance.PlayerData.Characters.Add(newChar);
        TamaManager.Instance.SpawnTama(newChar);

        VillageHistoryManager.Instance.RecordEvent("VillageHistory_TamaHatched", newChar.Name, newChar.RaceType.ToString());

        EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Claimed, NestIdx = _nestIdx, EggIdx = _eggIdx });
        DataManager.Instance.SaveData();
    }

    private EggCollectionMilestoneData GetCurrentMilestone(float _percent)
    {
        var milestones = DataManager.Instance.GameData.EggCollectionSettingData.Milestones;
        if (milestones == null || milestones.Count == 0) return null;

        return milestones.Where(m => _percent >= m.MinPercent)
                         .OrderByDescending(m => m.MinPercent)
                         .FirstOrDefault();
    }

    private void UpdateCollectionProgress(EggSettingDataElement _egg, List<string> _discoveredParts)
    {
        var progress = DataManager.Instance.PlayerData.EggEncyclopedia.GetProgress(_egg.Id);

        int totalPossible = 0;
        var allParts = DataManager.Instance.GameData.VisualPartsSettingData.PartsByCategoryDic;
        foreach (var categoryList in allParts.Values)
        {
            totalPossible += categoryList.Count(p => p.IsRaceAllowed(_egg.RaceId) && p.IsInPool(_egg.VisualPool));
        }

        progress.RegisterParts(_discoveredParts, totalPossible);
    }

    private StatBase GenerateStatBase(StatType _type, float _baseVal, double _hatchTime, List<StatGradeSettingDataElement> _grades, float _bonus = 1.0f)
    {
        StatGrade finalGrade = StatGrade.F;
        var sortedGrades = _grades.OrderBy(g => {
            List<string> order = new List<string> { "SSS", "SS", "S", "A", "B", "C", "D", "E", "F" };
            return order.IndexOf(g.Grade);
        }).ToList();

        foreach (var gradeInfo in sortedGrades)
        {
            if (gradeInfo.Grade == "F") continue;
            float prob = (float)(_hatchTime * gradeInfo.GradeFactor * _bonus);
            if (UnityEngine.Random.value < prob)
            {
                finalGrade = Enum.Parse<StatGrade>(gradeInfo.Grade, true);
                break;
            }
        }

        var selectedGradeInfo = DataManager.Instance.GameData.StatGradeSettingData.GradeDataDic[finalGrade.ToString()];
        float finalValue = _baseVal * selectedGradeInfo.InitialMultiplier;

        return new StatBase(_type, finalValue, finalGrade);
    }

    private StatGrade CalculateOverallGrade(Dictionary<StatType, StatBase> _stats)
    {
        int totalScore = 0;
        int count = 0;
        foreach (var stat in _stats.Values)
        {
            totalScore += (int)stat.Grade;
            count++;
        }
        return (StatGrade)Mathf.Clamp(Mathf.RoundToInt(totalScore / (float)count), 0, 8);
    }

    private void GenerateVisualDNA(TamaData _char, RaceSettingDataElement _race, EggSettingDataElement _egg)
    {
        if (_race.ReqParts == null || _race.ReqParts.Count == 0) return;
        var allPartsDic = DataManager.Instance.GameData.VisualPartsSettingData.PartsByCategoryDic;

        foreach (string categoryStr in _race.ReqParts)
        {
            if (!Enum.TryParse(categoryStr, out VisualPartType category)) continue;

            if (allPartsDic.TryGetValue(category, out var partsPool))
            {
                var candidates = partsPool.FindAll(p =>
                    _char.OverallGrade >= p.MinGrade &&
                    _char.OverallGrade <= p.MaxGrade &&
                    p.IsRaceAllowed(_race.Id) &&
                    p.IsInPool(_egg.VisualPool)
                );

                if (candidates.Count > 0)
                {
                    int totalWeight = candidates.Sum(p => p.Weight);
                    int randVal = UnityEngine.Random.Range(0, totalWeight);
                    int currentWeight = 0;
                    foreach (var c in candidates)
                    {
                        currentWeight += c.Weight;
                        if (randVal < currentWeight) { _char.VisualDNA[category] = c.Id; break; }
                    }
                }
            }
        }
    }

    private float GetRandomPersonality(Dictionary<string, PersonalitySettingDataElement> _dic, string _id)
    {
        if (_dic.TryGetValue(_id, out var data)) return UnityEngine.Random.Range(data.MinValue, data.MaxValue);
        return UnityEngine.Random.Range(40f, 60f);
    }

    public TimeSpan GetRemainingTime(int _nestIdx, int _eggIdx)
    {
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return TimeSpan.Zero;
        var remain = egg.EndTime - TimeManager.Instance.GetRealTime();
        return remain.TotalSeconds > 0 ? remain : TimeSpan.Zero;
    }

    public void OnDestroy() { m_Cts?.Cancel(); m_Cts?.Dispose(); }
}
