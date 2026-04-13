using CD.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class GameData
{
    private const string DataPath = "Data";

    public GlobalConfigSettingData GlobalConfigSettingData = new();
    public ItemSettingData ItemSettingData = new();
    public EggSettingData EggSettingData = new();
    public RaceSettingData RaceSettingData = new(); // 종족 데이터 추가
    public StatGradeSettingData StatGradeSettingData = new(); // 스탯 등급 데이터 추가
    public PersonalitySettingData PersonalitySettingData = new(); // 성향 설정 데이터 추가
    public SkillSettingData SkillSettingData = new(); // 스킬 데이터 추가
    public VisualPartsSettingData VisualPartsSettingData = new(); // 외형 파츠 데이터 추가
    public BuildingSettingData BuildingSettingData = new(); // 건물 데이터 추가
    public DungeonSettingData DungeonSettingData = new(); // 던전 데이터 추가
    
    public async UniTask InitAsync()
    {
        await InitLanguageDataAsync();
        await InitGlobalConfigSettingDataAsync();
        await InitItemDataAsync();
        await InitRaceDataAsync(); // 종족 데이터 초기화 추가
        await InitEggDataAsync();
        await InitStatGradeDataAsync(); // 스탯 등급 데이터 초기화 추가
        await InitPersonalityDataAsync(); // 성향 설정 데이터 초기화 추가
        await InitSkillDataAsync(); // 스킬 데이터 초기화 추가
        await InitVisualPartsDataAsync(); // 외형 파츠 데이터 초기화 추가
        await InitBuildingDataAsync(); // 건물 데이터 초기화 추가
        await InitDungeonDataAsync(); // 던전 데이터 초기화 추가

        CDLogger.Log("게임 데이터 초기화 완료", CDLogType.System);
    }

    #region 초기화 메서드
    private async UniTask InitLanguageDataAsync()
    {
        var curLang = LocalizingSystem.GetDeviceLanguage();
        string dataPath = $"{DataPath}/Language/Language_{curLang}.json";
        var parsedData = await JsonParser.ParseJsonToObjectByPathAsync<Dictionary<string,Dictionary<string,string>>>(dataPath);
        LocalizingManager.Instance.Initialize(curLang, parsedData);
    }
    private async UniTask InitGlobalConfigSettingDataAsync()
    {
        string dataPath = $"{DataPath}/GlobalConfig.json";
        GlobalConfigSettingData = await JsonParser.ParseJsonToObjectByPathAsync<GlobalConfigSettingData>(dataPath);
    }
    private async UniTask InitItemDataAsync()
    {
        string dataPath = $"{DataPath}/Item.json";
        ItemSettingData.ItemDatas = await JsonParser.ParseJsonToObjectByPathAsync<List<ItemSettingDataElement>>(dataPath);
        foreach(var data in ItemSettingData.ItemDatas)
        {
            ItemSettingData.ItemDataDic.TryAdd(data.Id, data);
        }
    }
    private async UniTask InitRaceDataAsync()
    {
        string dataPath = $"{DataPath}/Race.json";
        var raceList = await JsonParser.ParseJsonToObjectByPathAsync<List<RaceSettingDataElement>>(dataPath);
        if (raceList != null)
        {
            RaceSettingData.RaceDatas = raceList;
            foreach (var data in RaceSettingData.RaceDatas)
            {
                RaceSettingData.RaceDataDic.TryAdd(data.Id, data);
            }
        }
    }
    private async UniTask InitStatGradeDataAsync()
    {
        string dataPath = $"{DataPath}/StatGrade.json";
        var gradeList = await JsonParser.ParseJsonToObjectByPathAsync<List<StatGradeSettingDataElement>>(dataPath);
        if (gradeList != null)
        {
            StatGradeSettingData.GradeDatas = gradeList;
            foreach (var data in StatGradeSettingData.GradeDatas)
            {
                StatGradeSettingData.GradeDataDic.TryAdd(data.Grade, data);
            }
        }
    }
    private async UniTask InitPersonalityDataAsync()
    {
        string dataPath = $"{DataPath}/Personality.json";
        var personalityList = await JsonParser.ParseJsonToObjectByPathAsync<List<PersonalitySettingDataElement>>(dataPath);
        if (personalityList != null)
        {
            PersonalitySettingData.PersonalityDatas = personalityList;
            foreach (var data in PersonalitySettingData.PersonalityDatas)
            {
                PersonalitySettingData.PersonalityDataDic.TryAdd(data.Id, data);
            }
        }
    }
    private async UniTask InitEggDataAsync()
    {
        string dataPath = $"{DataPath}/Egg.json";
        var eggList = await JsonParser.ParseJsonToObjectByPathAsync<List<EggSettingDataElement>>(dataPath);
        if (eggList != null)
        {
            EggSettingData.EggDatas = eggList;
            foreach (var data in EggSettingData.EggDatas)
            {
                EggSettingData.EggDataDic.TryAdd(data.Id, data);
            }
        }
    }
    private async UniTask InitSkillDataAsync()
    {
        string dataPath = $"{DataPath}/Skill.json";
        var skillList = await JsonParser.ParseJsonToObjectByPathAsync<List<SkillSettingDataElement>>(dataPath);
        if (skillList != null)
        {
            SkillSettingData.SkillDatas = skillList;
            foreach (var data in SkillSettingData.SkillDatas)
            {
                SkillSettingData.SkillDataDic.TryAdd(data.Id, data);
            }
        }
    }
    private async UniTask InitVisualPartsDataAsync()
    {
        string dataPath = $"{DataPath}/VisualParts.json";
        var partsList = await JsonParser.ParseJsonToObjectByPathAsync<List<VisualPartsSettingDataElement>>(dataPath);
        if (partsList != null)
        {
            VisualPartsSettingData.PartsDatas = partsList;
            foreach (var data in VisualPartsSettingData.PartsDatas)
            {
                if (!VisualPartsSettingData.PartsByCategoryDic.ContainsKey(data.Category))
                {
                    VisualPartsSettingData.PartsByCategoryDic.Add(data.Category, new List<VisualPartsSettingDataElement>());
                }
                VisualPartsSettingData.PartsByCategoryDic[data.Category].Add(data);
            }
        }
    }
    private async UniTask InitBuildingDataAsync()
    {
        string dataPath = $"{DataPath}/Building.json";
        var buildingList = await JsonParser.ParseJsonToObjectByPathAsync<List<BuildingSettingDataElement>>(dataPath);
        if (buildingList != null)
        {
            BuildingSettingData.BuildingDatas = buildingList;
            foreach (var data in BuildingSettingData.BuildingDatas)
            {
                BuildingSettingData.BuildingDataDic.TryAdd(data.Id, data);
            }
        }
    }
    private async UniTask InitDungeonDataAsync()
    {
        string dataPath = $"{DataPath}/Dungeon.json";
        var dungeonList = await JsonParser.ParseJsonToObjectByPathAsync<List<DungeonSettingDataElement>>(dataPath);
        if (dungeonList != null)
        {
            DungeonSettingData.DungeonDatas = dungeonList;
            foreach (var data in DungeonSettingData.DungeonDatas)
            {
                DungeonSettingData.DungeonDataDic.TryAdd(data.Id, data);
            }
        }
    }
    #endregion

    public EggSettingDataElement GetEggDetail(string _itemId)
    {
        if (EggSettingData.EggDataDic.TryGetValue(_itemId, out var data)) return data;
        return null;
    }

    public RaceSettingDataElement GetRaceData(RaceType _raceType)
    {
        if (_raceType == RaceType.None) return null;

        if (RaceSettingData.RaceDataDic.TryGetValue(_raceType, out var data)) return data;
        return null;
    }
}
