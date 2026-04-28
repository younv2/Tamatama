using System.Linq;
using UnityEngine;
using CD.Core;

/// <summary>
/// 유저의 프로필 및 마을 통계 정보를 관리하는 시스템
/// </summary>
public static class ProfileSystem
{
    // [이벤트] 인구수 변동 시 호출
    public static System.Action OnPopulationChanged;

    // [마을 인구 정보]
    public static int CurrentPopulation => DataManager.Instance.PlayerData.Characters.Count;
    public static int MaxPopulation => CalculateMaxPopulation();

    // [마을 행복도(Mood)]
    public static float AverageStress => CalculateAverageStress();
    public static string VillageMoodEmoji => GetMoodEmoji(AverageStress);

    // [마을 등급 정보]
    public static string VillageGradeName => GetVillageGradeName(DataManager.Instance.PlayerData.Reputation);

    // [대표 타마 정보]
    public static TamaData RepresentativeTama
    {
        get
        {
            var pData = DataManager.Instance.PlayerData;
            if (string.IsNullOrEmpty(pData.RepresentativeTamaId))
                return pData.Characters.FirstOrDefault();
            
            return pData.Characters.FirstOrDefault(x => x.TamaId == pData.RepresentativeTamaId);
        }
    }

    private static string GetVillageGradeName(float _reputation)
    {
        if (_reputation < 100) return "폐허";
        if (_reputation < 500) return "작은 캠프";
        if (_reputation < 2000) return "그럭저럭 살만한 마을";
        if (_reputation < 5000) return "활기찬 마을";
        return "번성한 도시";
    }

    private static int CalculateMaxPopulation()
    {
        // GlobalConfig에서 기본 수용 인원 가져오기
        int baseCap = DataManager.Instance.GameData.GlobalConfigSettingData.MaxTamaCount;
        if (baseCap <= 0) baseCap = 10; // 방어 코드

        // TODO: 주거용 건물(InteractionType.Rest 등)의 개수나 레벨에 따라 합산 로직 추가
        return baseCap;
    }

    private static float CalculateAverageStress()
    {
        var characters = DataManager.Instance.PlayerData.Characters;
        if (characters.Count == 0) return 0;

        // 평균 스트레스 계산 (0 ~ 100)
        return characters.Average(x => x.CurrentStress);
    }

    private static string GetMoodEmoji(float _avgStress)
    {
        if (_avgStress < 30) return "😊"; // 평화로움
        if (_avgStress < 70) return "😐"; // 보통
        return "😠"; // 험악함
    }

    public static void SetNickname(string _name)
    {
        DataManager.Instance.PlayerData.Nickname = _name;
    }

    public static void SetRepresentativeTama(string _tamaId)
    {
        DataManager.Instance.PlayerData.RepresentativeTamaId = _tamaId;
    }
}
