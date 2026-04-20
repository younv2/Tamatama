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
}
