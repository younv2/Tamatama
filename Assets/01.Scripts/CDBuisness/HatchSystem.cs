// [2026-03-15] AI로 작성됨
using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class HatchSystem : Singleton<HatchSystem>, IInitializable
{
    private CancellationTokenSource m_Cts;

    private bool m_IsInit = false;

    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        m_Cts = new CancellationTokenSource();
        
        // DataManager가 초기화될 때까지 대기
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);
        
        if (DataManager.Instance.PlayerData == null)
        {
            CDLogger.LogError("[HatchSystem] PlayerData가 Null입니다. 타이머를 재개할 수 없습니다.");
            return;
        }

        CheckAndResumeHatchingTimers();
        
        m_IsInit = true; // 초기화 완료 표시
        CDLogger.Log("HatchSystem 초기화 완료", CDLogType.System);
    }

    private void CheckAndResumeHatchingTimers()
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg.State == HatchState.Hatching)
                {
                    // 이미 완료 시간이 지났다면 즉시 상태 업데이트
                    if (DateTime.Now >= egg.EndTime)
                    {
                        egg.State = HatchState.EndHatch;
                        EventBus.Publish(new HatchCompleteEvent { NestIdx = i, EggIdx = j });
                    }
                    else
                    {
                        // 아직 진행 중이면 타이머 다시 태움
                        StartHatchTimer(i, j, egg.EndTime).Forget();
                    }
                }
            }
        }
    }

    // 부화 시작 (성공 여부 반환)
    public bool StartHatch(string _itemId, int _nestIdx = -1, int _eggIdx = -1)
    {
        var playerData = DataManager.Instance.PlayerData;
        var eggDetail = DataManager.Instance.GameData.GetEggDetail(_itemId);

        if (eggDetail == null)
        {
            CDLogger.LogError($"알 상세 정보를 찾을 수 없습니다: {_itemId}");
            return false;
        }

        // 슬롯 자동 찾기 로직
        if (_nestIdx == -1 || _eggIdx == -1)
        {
            if (!FindFirstEmptySlot(out _nestIdx, out _eggIdx))
            {
                UIManager.Instance.ShowToastMessage("사용 가능한 빈 둥지가 없습니다!");
                return false; // 실패 반환
            }
        }

        var slotData = playerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];

        double duration = UnityEngine.Random.Range((float)eggDetail.MinHatchTime, (float)eggDetail.MaxHatchTime);
        
        if (!Enum.TryParse(eggDetail.RaceId, out slotData.RaceType))
        {
            CDLogger.LogError($"[HatchSystem] EggDetail의 RaceId를 파싱할 수 없습니다: {eggDetail.RaceId}");
            slotData.RaceType = RaceType.Race_Human;
        }

        slotData.State = HatchState.Hatching;
        slotData.StartTime = DateTime.Now;
        slotData.EndTime = DateTime.Now.AddSeconds(duration);
        slotData.TotalHatchTime = duration;

        CDLogger.Log($"{_itemId} 부화 시작! 종족: {slotData.RaceType}, Nest[{_nestIdx}] Slot[{_eggIdx}], 완료 예정: {slotData.EndTime}", CDLogType.Gameplay);

        // 타이머 시작
        StartHatchTimer(_nestIdx, _eggIdx, slotData.EndTime).Forget();
        
        // 아이템 소모를 위해 인벤토리 갱신 이벤트 발행
        EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });
        
        return true; // 성공 반환
    }

    private async UniTaskVoid StartHatchTimer(int _nestIdx, int _eggIdx, DateTime _endTime)
    {
        var remain = _endTime - DateTime.Now;
        if (remain.TotalMilliseconds > 0)
        {
            // 남은 시간만큼 대기 (Update 없이 한 번만!)
            await UniTask.Delay(remain, cancellationToken: m_Cts.Token);
        }

        // 상태 변경 및 저장
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State == HatchState.Hatching)
        {
            egg.State = HatchState.EndHatch;
            
            CDLogger.Log($"알 부화 완료! Nest[{_nestIdx}], Egg[{_eggIdx}]", CDLogType.Gameplay);
            
            // 완료 이벤트 발행 (DataManager가 감지하여 저장 + UI 갱신)
            EventBus.Publish(new HatchCompleteEvent { NestIdx = _nestIdx, EggIdx = _eggIdx });
        }
    }

    // 빈 슬롯 찾기 도우미
    private bool FindFirstEmptySlot(out int _nestIdx, out int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                if (nests[i].Eggs[j].State == HatchState.Empty)
                {
                    _nestIdx = i;
                    _eggIdx = j;
                    return true;
                }
            }
        }
        _nestIdx = -1;
        _eggIdx = -1;
        return false;
    }

    // 모든 슬롯의 부화 완료 여부 체크 (수동 호출용 유지)
    public void CheckAllHatchingProgress()
    {
        // 초기화되지 않았거나 데이터가 아직 로드되지 않은 경우 실행 차단
        if (!m_IsInit || DataManager.Instance?.PlayerData?.HatchData?.Nests == null)
            return;

        var nests = DataManager.Instance.PlayerData.HatchData.Nests;

        for (int i = 0; i < nests.Count; i++)
        {
            if (nests[i].Eggs == null) continue;

            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg != null && egg.State == HatchState.Hatching && DateTime.Now >= egg.EndTime)
                {
                    egg.State = HatchState.EndHatch;
                    CDLogger.Log($"알 부화 완료! Nest[{i}], Egg[{j}]", CDLogType.Gameplay);
                    EventBus.Publish(new HatchCompleteEvent { NestIdx = i, EggIdx = j });
                }
            }
        }
    }

    public void ClaimHatchResult(int _nestIdx, int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var egg = nests[_nestIdx].Eggs[_eggIdx];

        if (egg.State != HatchState.EndHatch) return;

        // 1. 데이터 가져오기
        var raceData = DataManager.Instance.GameData.GetRaceData(egg.RaceType);
        var statGrades = DataManager.Instance.GameData.StatGradeSettingData.GradeDatas;

        if (raceData == null)
        {
            CDLogger.LogError($"종족 정보를 찾을 수 없습니다: {egg.RaceType}");
            return;
        }

        // 2. 캐릭터 기본 생성
        CharacterData newChar = new CharacterData();
        newChar.RaceType = egg.RaceType;
        newChar.Name = $"{egg.RaceType}_{UnityEngine.Random.Range(100, 999)}"; // 임시 이름
        newChar.BaseBodyId = raceData.BaseBodyId;

        // 2.5 성향 초기화 (JSON 데이터 기반 랜덤 부여)
        var pData = DataManager.Instance.GameData.PersonalitySettingData.PersonalityDataDic;
        newChar.Tendency.Boldness = GetRandomPersonality(pData, "Boldness");
        newChar.Tendency.Efficiency = GetRandomPersonality(pData, "Efficiency");
        newChar.Tendency.Aggression = GetRandomPersonality(pData, "Aggression");
        newChar.Tendency.Mindset = GetRandomPersonality(pData, "Mindset");

        // 3. 스탯 등급 및 수치 결정
        // 6대 스탯 각각 독립적으로 등급 추첨
        newChar.Stats.STR = GenerateIndividualStat(raceData.BaseSTR, egg.TotalHatchTime, statGrades);
        newChar.Stats.AGI = GenerateIndividualStat(raceData.BaseAGI, egg.TotalHatchTime, statGrades);
        newChar.Stats.INT = GenerateIndividualStat(raceData.BaseINT, egg.TotalHatchTime, statGrades);
        newChar.Stats.LUK = GenerateIndividualStat(raceData.BaseLUK, egg.TotalHatchTime, statGrades);
        newChar.Stats.STA = GenerateIndividualStat(raceData.BaseSTA, egg.TotalHatchTime, statGrades);
        newChar.Stats.END = GenerateIndividualStat(raceData.BaseEND, egg.TotalHatchTime, statGrades);

        // 3.5 종합 등급 계산
        newChar.OverallGrade = CalculateOverallGrade(newChar.Stats);

        // 4. 적성 및 외형 DNA 결정
        newChar.Aptitude = (AptitudeType)UnityEngine.Random.Range(0, 3);
        GenerateVisualDNA(newChar, raceData);

        // 5. 스킬 할당
        if (!string.IsNullOrEmpty(raceData.FixedSkill1)) newChar.FixedSkills.Add(raceData.FixedSkill1);
        
        // 전역 스킬 풀에서 랜덤 스킬 2개 추첨
        var allSkills = DataManager.Instance.GameData.SkillSettingData.SkillDatas;
        var randomSkillPool = allSkills.FindAll(x => x.IsRandomGet);
        
        if (randomSkillPool.Count > 0)
        {
            // 중복 없이 2개 추첨
            int count = Mathf.Min(2, randomSkillPool.Count);
            List<SkillSettingDataElement> tempPool = new List<SkillSettingDataElement>(randomSkillPool);
            
            for (int i = 0; i < count; i++)
            {
                int randIdx = UnityEngine.Random.Range(0, tempPool.Count);
                newChar.RandomSkills.Add(tempPool[randIdx].Id);
                tempPool.RemoveAt(randIdx);
            }
        }

        // 6. 플레이어 데이터에 추가
        DataManager.Instance.PlayerData.Characters.Add(newChar);
        CDLogger.Log($"새로운 타마 탄생! 이름: {newChar.Name}, 종합 등급: {newChar.OverallGrade}", CDLogType.Gameplay);

        // 7. 슬롯 초기화
        egg.State = HatchState.Empty;
        egg.RaceType = RaceType.None;
        egg.TotalHatchTime = 0;

        EventBus.Publish(new HatchCompleteEvent { NestIdx = _nestIdx, EggIdx = _eggIdx });
        
        // 데이터 저장 트리거 (DataManager 등에서 처리한다고 가정)
    }

    private StatGrade CalculateOverallGrade(StatData _stats)
    {
        // SSS=8 ~ F=0 점수 합산
        int totalScore = 0;
        totalScore += (int)_stats.STR.Grade;
        totalScore += (int)_stats.AGI.Grade;
        totalScore += (int)_stats.INT.Grade;
        totalScore += (int)_stats.LUK.Grade;
        totalScore += (int)_stats.STA.Grade;
        totalScore += (int)_stats.END.Grade;

        // 평균 계산 (관대한 반올림을 위해 0.5f 더함)
        float avg = totalScore / 6f;
        int finalScore = Mathf.Clamp(Mathf.RoundToInt(avg), 0, 8);

        return (StatGrade)finalScore;
    }

    private void GenerateVisualDNA(CharacterData _char, RaceSettingDataElement _race)
    {
        if (_race.ReqParts == null || _race.ReqParts.Count == 0) return;

        var allPartsDic = DataManager.Instance.GameData.VisualPartsSettingData.PartsByCategoryDic;

        foreach (VisualPartType category in _race.ReqParts)
        {
            if (allPartsDic.TryGetValue(category, out var partsPool))
            {
                // 조건에 맞는 파츠 필터링: 등급 범위 내 + 종족 제한
                var candidates = partsPool.FindAll(p => 
                    _char.OverallGrade >= p.MinGrade && 
                    _char.OverallGrade <= p.MaxGrade &&
                    p.IsRaceAllowed(_race.Id)
                );

                if (candidates.Count > 0)
                {
                    // Weight 기반 랜덤 선택
                    int totalWeight = 0;
                    foreach (var c in candidates) totalWeight += c.Weight;

                    int randVal = UnityEngine.Random.Range(0, totalWeight);
                    int currentWeight = 0;
                    foreach (var c in candidates)
                    {
                        currentWeight += c.Weight;
                        if (randVal < currentWeight)
                        {
                            _char.VisualDNA[category] = c.Id;
                            break;
                        }
                    }
                }
            }
        }
    }

    private IndividualStat GenerateIndividualStat(float _baseValue, double _hatchTime, List<StatGradeSettingDataElement> _grades)
    {
        // 1. 등급 결정 (상위 등급부터 판정)
        StatGrade finalGrade = StatGrade.F;
        
        // SSS부터 역순으로 정렬되어 있다고 가정 (또는 직접 정렬)
        var sortedGrades = new List<StatGradeSettingDataElement>(_grades);
        sortedGrades.Sort((a, b) => {
            // SSS가 가장 먼저 오도록
            List<string> order = new List<string> { "SSS", "SS", "S", "A", "B", "C", "D", "E", "F" };
            return order.IndexOf(a.Grade).CompareTo(order.IndexOf(b.Grade));
        });

        foreach (var gradeInfo in sortedGrades)
        {
            if (gradeInfo.Grade == "F") continue;

            float prob = (float)(_hatchTime * gradeInfo.GradeFactor);
            if (UnityEngine.Random.value < prob)
            {
                finalGrade = Enum.Parse<StatGrade>(gradeInfo.Grade, true);
                break;
            }
        }

        // 2. 최종 수치 계산 (공식: 종족 베이스 * 초기 보정치)
        var selectedGradeInfo = DataManager.Instance.GameData.StatGradeSettingData.GradeDataDic[finalGrade.ToString()];
        float finalValue = _baseValue * selectedGradeInfo.InitialMultiplier;

        return new IndividualStat { Grade = finalGrade, Value = finalValue };
    }

    private float GetRandomPersonality(Dictionary<string, PersonalitySettingDataElement> _dic, string _id)
    {
        if (_dic.TryGetValue(_id, out var data))
        {
            return UnityEngine.Random.Range(data.MinValue, data.MaxValue);
        }
        
        // 데이터가 아예 없을 경우에만 최후의 수단으로 중립 범위 반환
        CDLogger.LogWarning($"[HatchSystem] 성향 데이터({_id})를 찾을 수 없습니다. 기본 범위를 사용합니다.");
        return UnityEngine.Random.Range(40f, 60f); 
    }

    public TimeSpan GetRemainingTime(int _nestIdx, int _eggIdx)
    {
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return TimeSpan.Zero;

        var remain = egg.EndTime - DateTime.Now;
        return remain.TotalSeconds > 0 ? remain : TimeSpan.Zero;
    }

    public void OnDestroy()
    {
        m_Cts?.Cancel();
        m_Cts?.Dispose();
    }
}
