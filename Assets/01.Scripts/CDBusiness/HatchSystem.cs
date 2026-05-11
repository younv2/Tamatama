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

    public bool StartHatch(string _originalItemId, EggSettingDataElement _eggDetail, int _nestIdx = -1, int _eggIdx = -1)
    {
        if (_eggDetail == null) return false;

        // [추가] 인구 제한 체크 (PlayerData와 GlobalConfig 직접 참조)
        var pData = DataManager.Instance.PlayerData;
        var config = DataManager.Instance.GameData.GlobalConfigSettingData;
        if (pData.Characters.Count >= config.MaxTamaCount)
        {
            UIManager.Instance.ShowToastMessage("마을 인구수가 가득 찼습니다! (인구 제한)");
            return false;
        }

        if (_nestIdx == -1 || _eggIdx == -1)
        {
            if (!FindFirstEmptySlot(out _nestIdx, out _eggIdx))
            {
                UIManager.Instance.ShowToastMessage("사용 가능한 빈 둥지가 없습니다!");
                return false;
            }
        }

        var slotData = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        double duration = UnityEngine.Random.Range((float)_eggDetail.MinHatchTime, (float)_eggDetail.MaxHatchTime);
        
        // [수정] 수집률(%) 기반 보너스 적용
        var progress = DataManager.Instance.PlayerData.EggEncyclopedia.GetProgress(_eggDetail.Id);
        var milestone = GetCurrentMilestone(progress.DiscoveryPercent);
        if (milestone != null)
        {
            duration = duration * (1.0f - milestone.TimeReduceRate);
        }

        slotData.RaceType = _eggDetail.RaceId;
        slotData.ItemId = _originalItemId;
        slotData.State = HatchState.Hatching;
        slotData.StartTime = TimeManager.Instance.GetRealTime();
        slotData.EndTime = slotData.StartTime.AddSeconds(duration);
        slotData.TotalHatchTime = duration;

        CDLogger.Log($"{_originalItemId} 부화 시작! (수집률 {progress.DiscoveryPercent:F1}% 반영 후 기간: {duration:F1}s)", CDLogType.Gameplay);
        return true;
    }

    private EggCollectionMilestoneData GetCurrentMilestone(float _percent)
    {
        var milestones = DataManager.Instance.GameData.EggCollectionSettingData.Milestones;
        if (milestones == null || milestones.Count == 0) return null;
        
        // 요구 퍼센트가 현재 퍼센트보다 작거나 같은 것 중 가장 큰 퍼센트 찾기
        return milestones.Where(m => _percent >= m.MinPercent)
                         .OrderByDescending(m => m.MinPercent)
                         .FirstOrDefault();
    }

    private bool FindFirstEmptySlot(out int _nestIdx, out int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                if (nests[i].Eggs[j].State == HatchState.Empty)
                {
                    _nestIdx = i; _eggIdx = j; return true;
                }
            }
        }
        _nestIdx = -1; _eggIdx = -1; return false;
    }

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

    public void ReduceHatchTime(int _nestIdx, int _eggIdx, float _time)
    {
        var nest = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx];
        var egg = nest.Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return;

        egg.EndTime = egg.EndTime.AddSeconds(-_time);
        if (GetRemainingTime(_nestIdx, _eggIdx).TotalSeconds <= 0)
        {
            egg.State = HatchState.EndHatch;
        }
    }

    public void InstanceHatch(int _nestIdx, int _eggIdx)
    {
        var nest = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx];
        var egg = nest.Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return;

        egg.EndTime = egg.StartTime;
        egg.State = HatchState.EndHatch;
    }

    public void CancelHatch(int _nestIdx, int _eggIdx)
    {
        var nest = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx];
        var egg = nest.Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return;

        CDLogger.Log($"부화 취소됨: {egg.ItemId} (Nest: {_nestIdx}, Slot: {_eggIdx})", CDLogType.Gameplay);

        egg.State = HatchState.Empty;
        egg.ItemId = string.Empty;
        egg.RaceType = RaceType.None;
        egg.TotalHatchTime = 0;

        EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Canceled, NestIdx = _nestIdx, EggIdx = _eggIdx });
    }

    public void ClaimHatchResult(int _nestIdx, int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var egg = nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State != HatchState.EndHatch) return;

        // [추가] 인구 제한 체크 (PlayerData와 GlobalConfig 직접 참조)
        var playerData = DataManager.Instance.PlayerData;
        var config = DataManager.Instance.GameData.GlobalConfigSettingData;
        if (playerData.Characters.Count >= config.MaxTamaCount)
        {
            UIManager.Instance.ShowToastMessage("마을 인구수가 가득 찼습니다! (인구 제한)");
            return;
        }

        var itemData = DataManager.Instance.GameData.ItemSettingData.ItemDataDic[egg.ItemId];
        var eggDetail = DataManager.Instance.GameData.EggSettingData.EggDataDic[itemData.TargetId];
        var raceData = DataManager.Instance.GameData.GetRaceData(egg.RaceType);
        var statGrades = DataManager.Instance.GameData.StatGradeSettingData.GradeDatas;
        
        if (raceData == null || eggDetail == null) return;

        TamaData newChar = new TamaData();
        newChar.RaceType = egg.RaceType;
        newChar.Name = $"{egg.RaceType}_{UnityEngine.Random.Range(100, 999)}";

        // [복구] 성향 초기화
        var personalityData = DataManager.Instance.GameData.PersonalitySettingData.PersonalityDataDic;
        newChar.Tendency.Boldness = GetRandomPersonality(personalityData, "Boldness");
        newChar.Tendency.Efficiency = GetRandomPersonality(personalityData, "Efficiency");
        newChar.Tendency.Sociability = GetRandomPersonality(personalityData, "Sociability");
        newChar.Tendency.Mindset = GetRandomPersonality(personalityData, "Mindset");

        // 보너스 계산
        float gradeBonus = 1.0f;
        var progress = DataManager.Instance.PlayerData.EggEncyclopedia.GetProgress(eggDetail.Id);
        var milestone = GetCurrentMilestone(progress.DiscoveryPercent);
        if (milestone != null) gradeBonus = milestone.GradeBonus;

        // 스탯 생성
        StatType[] mainStats = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        foreach (StatType type in mainStats)
        {
            float baseVal = raceData.GetBaseStat(type);
            newChar.AllStats[type] = GenerateStatBase(type, baseVal, egg.TotalHatchTime, statGrades, gradeBonus);
        }

        newChar.OverallGrade = CalculateOverallGrade(newChar.AllStats);
        newChar.RefreshDerivedStats();
        newChar.HP.Refresh(true);
        newChar.Energy.Refresh(true);

        newChar.Aptitude = (AptitudeType)UnityEngine.Random.Range(0, 3);

        // [추가] 직업 할당 (Novice 1%, 전문직 99% 균등 분배)
        float rand = UnityEngine.Random.value;
        if (rand < 0.01f) // 1% 확률로 Novice
        {
            newChar.JobType = JobType.Novice;
        }
        else // 나머지 99% 확률로 전문직 중 하나
        {
            // None과 Novice를 제외한 실제 전문직 중 선택
            var jobTypes = Enum.GetValues(typeof(JobType))
                               .Cast<JobType>()
                               .Where(j => j != JobType.None && j != JobType.Novice)
                               .ToList();
                               
            if (jobTypes.Count > 0)
            {
                newChar.JobType = jobTypes[UnityEngine.Random.Range(0, jobTypes.Count)];
            }
            else
            {
                newChar.JobType = JobType.Novice;
            }
        }
        CDLogger.Log($"[부화] {newChar.Name}의 직업이 {newChar.JobType}로 결정되었습니다.", CDLogType.Gameplay);

        GenerateVisualDNA(newChar, raceData, eggDetail); 

        // [추가] 수집률 업데이트 (방금 태어난 타마의 파츠 등록)
        UpdateCollectionProgress(eggDetail, newChar.VisualDNA.Values.ToList());

        if (!string.IsNullOrEmpty(raceData.FixedSkill1)) newChar.FixedSkills.Add(raceData.FixedSkill1);
        
        var allSkills = DataManager.Instance.GameData.SkillSettingData.SkillDatas;
        var randomSkillPool = allSkills.FindAll(x => x.IsRandomGetWhenHatch);
        if (randomSkillPool.Count > 0)
        {
            var selected = randomSkillPool.OrderBy(x => UnityEngine.Random.value).Take(2);
            foreach(var s in selected) newChar.RandomSkills.Add(s.Id);
        }

        DataManager.Instance.PlayerData.Characters.Add(newChar);
        TamaManager.Instance.SpawnTama(newChar);

        // [추가] 마을 역사 기록
        VillageHistoryManager.Instance.RecordEvent("VillageHistory_TamaHatched", newChar.Name, newChar.RaceType.ToString());

        egg.State = HatchState.Empty;
        EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Claimed, NestIdx = _nestIdx, EggIdx = _eggIdx });
        
        SaveManager.Instance.SaveData(GlobalData.Key.PlayerData, DataManager.Instance.PlayerData);
    }

    private void UpdateCollectionProgress(EggSettingDataElement _egg, List<string> _discoveredParts)
    {
        var progress = DataManager.Instance.PlayerData.EggEncyclopedia.GetProgress(_egg.Id);
        
        // 이 알에서 나올 수 있는 전체 파츠 수 계산
        int totalPossible = 0;
        var allParts = DataManager.Instance.GameData.VisualPartsSettingData.PartsByCategoryDic;
        foreach (var categoryList in allParts.Values)
        {
            // 1. 종족 제한 체크 && 2. 비주얼 풀 체크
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
