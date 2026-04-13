using CD.Core;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class GameData
{
    private const string DataPath = "Data";

    // 데이터 객체들 (기존과 동일)
    public GlobalConfigSettingData GlobalConfigSettingData = new();
    public ItemSettingData ItemSettingData = new();
    public EggSettingData EggSettingData = new();
    public RaceSettingData RaceSettingData = new();
    public JobSettingData JobSettingData = new();
    public StatGradeSettingData StatGradeSettingData = new();
    public PersonalitySettingData PersonalitySettingData = new();
    public SkillSettingData SkillSettingData = new();
    public VisualPartsSettingData VisualPartsSettingData = new();
    public BuildingSettingData BuildingSettingData = new();
    public DungeonSettingData DungeonSettingData = new();

    public async UniTask InitAsync()
    {
        // 1. 개별 구조가 다른 로직들
        await InitLanguageDataAsync();
        await InitGlobalConfigSettingDataAsync();
        await InitVisualPartsDataAsync(); // 얜 Category별 분류라 따로 둠

        // 2. 반복되는 리스트/딕셔너리 구조 로딩 (병렬 처리로 속도 업!)
        await UniTask.WhenAll(
            LoadDataAsync($"{DataPath}/Item.json", ItemSettingData.ItemDatas, ItemSettingData.ItemDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Race.json", RaceSettingData.RaceDatas, RaceSettingData.RaceDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Job.json", JobSettingData.JobDatas, JobSettingData.JobDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Egg.json", EggSettingData.EggDatas, EggSettingData.EggDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/StatGrade.json", StatGradeSettingData.GradeDatas, StatGradeSettingData.GradeDataDic, d => d.Grade),
            LoadDataAsync($"{DataPath}/Personality.json", PersonalitySettingData.PersonalityDatas, PersonalitySettingData.PersonalityDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Skill.json", SkillSettingData.SkillDatas, SkillSettingData.SkillDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Building.json", BuildingSettingData.BuildingDatas, BuildingSettingData.BuildingDataDic, d => d.Id),
            LoadDataAsync($"{DataPath}/Dungeon.json", DungeonSettingData.DungeonDatas, DungeonSettingData.DungeonDataDic, d => d.Id)
        );

        CDLogger.Log("게임 데이터 초기화 완료", CDLogType.System);
    }

    /// <summary>
    /// 공통 데이터 로드 메서드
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
            targetList.Clear();
            targetList.AddRange(list);
            foreach (var data in list)
            {
                TKey key = keySelector(data);
                targetDic.TryAdd(key, data);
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

    private async UniTask InitVisualPartsDataAsync()
    {
        string dataPath = $"{DataPath}/VisualParts.json";
        var partsList = await JsonParser.ParseJsonToObjectByPathAsync<List<VisualPartsSettingDataElement>>(dataPath);
        if (partsList != null)
        {
            VisualPartsSettingData.PartsDatas = partsList;
            foreach (var data in partsList)
            {
                if (!VisualPartsSettingData.PartsByCategoryDic.ContainsKey(data.Category))
                {
                    VisualPartsSettingData.PartsByCategoryDic.Add(data.Category, new List<VisualPartsSettingDataElement>());
                }
                VisualPartsSettingData.PartsByCategoryDic[data.Category].Add(data);
            }
        }
    }
    #endregion

    // Getter 메서드들 (기존과 동일)
    public EggSettingDataElement GetEggDetail(string _itemId) => 
        EggSettingData.EggDataDic.GetValueOrDefault(_itemId);

    public RaceSettingDataElement GetRaceData(RaceType _raceType) => 
        (_raceType == RaceType.None) ? null : RaceSettingData.RaceDataDic.GetValueOrDefault(_raceType);
}