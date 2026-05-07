using CD.Core;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Linq;

public class GameData
{
    private const string DataPath = "Data";

    // 데이터 객체들
    public GlobalConfigSettingData GlobalConfigSettingData = new();
    public ItemSettingData ItemSettingData = new();
    public EggSettingData EggSettingData = new();
    public EggCollectionSettingData EggCollectionSettingData = new();
    public RaceSettingData RaceSettingData = new();
    public JobSettingData JobSettingData = new();
    public StatGradeSettingData StatGradeSettingData = new();
    public PersonalitySettingData PersonalitySettingData = new();
    public SkillSettingData SkillSettingData = new();
    public VisualPartsSettingData VisualPartsSettingData = new();
    public BuildingSettingData BuildingSettingData = new();
    public DungeonSettingData DungeonSettingData = new();
    public RuneSettingData RuneSettingData = new();
    public QuestSettingData QuestSettingData = new();
    public DialogueSettingData DialogueSettingData = new();
    public ContentUnlockSettingData ContentUnlockSettingData = new();

    public async UniTask InitAsync()
    {
        // 1. 특수 구조 로직 (언어, 전역 설정)
        await InitLanguageDataAsync();
        await InitGlobalConfigSettingDataAsync();

        // 2. 모든 데이터 로딩 (병렬 처리)
        await UniTask.WhenAll(
            LoadDataAsync($"{DataPath}/Item.json", ItemSettingData.ItemDatas, ItemSettingData.ItemDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Race.json", RaceSettingData.RaceDatas, RaceSettingData.RaceDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Job.json", JobSettingData.JobDatas, JobSettingData.JobDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Egg.json", EggSettingData.EggDatas, EggSettingData.EggDataDic, d => d.Id),
            LoadEggCollectionAsync($"{DataPath}/EggCollection.json"),
            LoadDataAsync($"{DataPath}/StatGrade.json", StatGradeSettingData.GradeDatas, StatGradeSettingData.GradeDataDic, d => d.Grade),
            LoadDataAsync($"{DataPath}/Personality.json", PersonalitySettingData.PersonalityDatas, PersonalitySettingData.PersonalityDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Skill.json", SkillSettingData.SkillDatas, SkillSettingData.SkillDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Building.json", BuildingSettingData.BuildingDatas, null, d => d.Id), // Dic은 Init에서 수동 생성
            LoadDataAsync($"{DataPath}/Dungeon.json", DungeonSettingData.DungeonDatas, DungeonSettingData.DungeonDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Quest.json", QuestSettingData.QuestDatas, QuestSettingData.QuestDataDic, d => d.Id),
            LoadGroupedDataAsync($"{DataPath}/Dialogue.json", DialogueSettingData.DialogueDatas, DialogueSettingData.DialogueGroupDic, d => d.GroupId),
            LoadDataAsync($"{DataPath}/ContentUnlock.json", ContentUnlockSettingData.ContentUnlockDatas, ContentUnlockSettingData.ContentUnlockDataDic, d => d.Id),
            
            // 룬 데이터 로드 (중첩 딕셔너리 구조 직접 파싱)
            UniTask.Create(async () => {
                var data = await JsonParser.ParseJsonToObjectByPathAsync<RuneSettingData>($"{DataPath}/Rune.json");
                if (data != null) {
                    RuneSettingData.RuneConfig = data.RuneConfig;
                    RuneSettingData.RuneSet = data.RuneSet;
                    RuneSettingData.RunePool = data.RunePool;
                }
            }),
            
            // ⭐ [NEW] 그룹화 데이터 로드 (VisualParts 전용)
            LoadGroupedDataAsync($"{DataPath}/VisualParts.json", VisualPartsSettingData.PartsDatas, VisualPartsSettingData.PartsByCategoryDic, d => d.Category)
        );

        // 추가 초기화 로직 (사전 계산된 딕셔너리 등)
        QuestSettingData.Init();
        DialogueSettingData.Init();
        ContentUnlockSettingData.Init();
        BuildingSettingData.Init();

        CDLogger.Log("게임 데이터 초기화 완료", CDLogType.System);
    }

    /// <summary>
    /// 공통 데이터 로드 (1:1 매핑)
    /// </summary>
    private async UniTask LoadDataAsync<TElement, TKey>(
        string path, 
        List<TElement> targetList, 
        Dictionary<TKey, TElement> targetDic, 
        Func<TElement, TKey> keySelector)
    {
        var list = await JsonParser.ParseJsonToObjectByPathAsync<List<TElement>>(path);
        if (list != null)
        {
            targetList?.Clear();
            targetList?.AddRange(list);
            targetDic?.Clear();
            foreach (var data in list)
            {
                TKey key = keySelector(data);
                targetDic?.TryAdd(key, data);
            }
        }
    }

    /// <summary>
    /// 공통 데이터 로드 (그룹화 매핑 - 1:N)
    /// </summary>
    private async UniTask LoadGroupedDataAsync<TElement, TKey>(
        string path, 
        List<TElement> targetList,
        Dictionary<TKey, List<TElement>> targetDic, 
        Func<TElement, TKey> keySelector)
    {
        var list = await JsonParser.ParseJsonToObjectByPathAsync<List<TElement>>(path);
        if (list != null)
        {
            targetList?.Clear();
            targetList?.AddRange(list);
            targetDic?.Clear();
            foreach (var data in list)
            {
                TKey key = keySelector(data);
                if (!targetDic.ContainsKey(key))
                {
                    targetDic.Add(key, new List<TElement>());
                }
                targetDic[key].Add(data);
            }
        }
    }

    #region 특수 초기화 메서드
    private async UniTask InitLanguageDataAsync()
    {
        var curLang = LocalizingSystem.GetDeviceLanguage();
        string dataPath = $"{DataPath}/Language/Language_{curLang}.json";
        var parsedData = await JsonParser.ParseJsonToObjectByPathAsync<Dictionary<string, Dictionary<string, string>>>(dataPath);
        LocalizingManager.Instance.Initialize(curLang, parsedData);
    }

    private async UniTask InitGlobalConfigSettingDataAsync()
    {
        string dataPath = $"{DataPath}/GlobalConfig.json";
        GlobalConfigSettingData = await JsonParser.ParseJsonToObjectByPathAsync<GlobalConfigSettingData>(dataPath);
    }
    #endregion

    public EggSettingDataElement GetEggDetail(string _itemId) => 
        EggSettingData.EggDataDic.GetValueOrDefault(_itemId);

    public RaceSettingDataElement GetRaceData(RaceType _raceType) => 
        (_raceType == RaceType.None) ? null : RaceSettingData.RaceDataDic.GetValueOrDefault(_raceType);

    /// <summary>
    /// EggCollection 전용 로드 로직 (수집률 마일스톤 리스트 구성)
    /// </summary>
    private async UniTask LoadEggCollectionAsync(string path)
    {
        var list = await JsonParser.ParseJsonToObjectByPathAsync<List<EggCollectionMilestoneData>>(path);
        if (list != null)
        {
            EggCollectionSettingData.Milestones.Clear();
            // 수집률 순으로 정렬하여 저장
            EggCollectionSettingData.Milestones.AddRange(list.OrderBy(m => m.MinPercent));
        }
    }
}
