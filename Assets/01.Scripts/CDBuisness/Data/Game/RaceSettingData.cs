using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using CD.Core;

[Serializable]
public class RaceSettingData
{
    public List<RaceSettingDataElement> RaceDatas = new();
    public Dictionary<RaceType, RaceSettingDataElement> RaceDataDic = new();
}

[Serializable]
public class RaceSettingDataElement
{
    public RaceType Id;           // Enum으로 자동 매핑
    public string NameKey;      // 종족 이름 로컬라이징 키

    public StatGroup Base;      // 시트의 Base.STR, Base.AGI 등이 이 안으로 쏙 들어옴!

    public string FixedSkill1;
    public string BaseBodyId;

    [JsonConverter(typeof(SingleOrArrayConverter<VisualPartType>))]
    public List<VisualPartType> ReqParts = new(); // Enum 리스트로 자동 매핑

    public float GetBaseStat(StatType _type) => Base[_type];
}

[Serializable]
public struct StatGroup
{
    public float STR;
    public float AGI;
    public float INT;
    public float LUK;
    public float VIT;
    public float END;

    // 인덱서 추가로 루프에서 사용 가능하게 함
    public float this[StatType type]
    {
        get
        {
            return type switch
            {
                StatType.STR => STR,
                StatType.AGI => AGI,
                StatType.INT => INT,
                StatType.LUK => LUK,
                StatType.VIT => VIT,
                StatType.END => END,
                _ => 0f
            };
        }
    }
}
