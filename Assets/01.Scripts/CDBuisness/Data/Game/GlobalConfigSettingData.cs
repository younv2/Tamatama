using System;
using System.Collections.Generic;

[Serializable]
public class GlobalConfigSettingData
{
    public int MaxNestAmount;
    public int BaseHatchEggAmountInNest;
    public int MaxHatchEggAmountInNest;
    public float AdHatchReduceTime;
    public int MaxDungeonPartySize; // [신규] 던전 최대 파티 인원수
    public float WaitDungeonEventTime; // [신규] 던전 돌발 이벤트 대기 시간 (초)
    public float BasicFeeRatio; // [신규] 거래 기본 수수료율
    public long NewUserGoldAmount; // [신규] 신규 유저 초기 골드
    public int MaxTamaCount; // [신규] 기본 최대 타마 수용 인원
}
