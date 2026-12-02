// [2026-03-15] AI로 작성됨
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class HatchData
{
    [JsonProperty("Nests")] public List<HatchNestData> Nests = new();

    public void SetupData(int _maxNestAmount, int _maxEggAmount, int _baseEggAmount)
    {
        foreach (var nest in Nests)
        {
            nest.SetupNest(_maxEggAmount, _baseEggAmount);
        }
        while (Nests.Count < _maxNestAmount)
        {
            var nestData = new HatchNestData();

            nestData.SetupNest(_maxEggAmount, _baseEggAmount, isNewNest: true);

            Nests.Add(nestData);
        }
    }
}

[Serializable]
public class HatchNestData
{
    [JsonProperty("Eggs")] public List<HatchEggData> Eggs = new();

    public void SetupNest(int _maxEggAmount, int _baseEggAmount, bool isNewNest = false)
    {

        int currentEggCount = Eggs.Count;

        while (Eggs.Count < _maxEggAmount)
        {
            var eggData = new HatchEggData();

            if (isNewNest)
            {
                eggData.State = (Eggs.Count < _baseEggAmount) ? HatchState.Empty : HatchState.Locked;
            }
            else
            {
                eggData.State = HatchState.Locked;
            }

            Eggs.Add(eggData);
        }
    }
}

[Serializable]
public class HatchEggData
{
    [JsonProperty("ItemId")] public string ItemId;
    [JsonProperty("Race")] public RaceType RaceType;
    [JsonProperty("State")] public HatchState State;

    // DateTime 대신 long(Unix Timestamp)을 사용하여 용량 최적화
    [JsonIgnore] public DateTime StartTime;
    [JsonIgnore] public DateTime EndTime;

    [JsonProperty("StartTick")] public long StartTicks { get => StartTime.Ticks; set => StartTime = new DateTime(value); }
    [JsonProperty("EndTick")] public long EndTicks { get => EndTime.Ticks; set => EndTime = new DateTime(value); }
    
    [JsonProperty("TotalTime")] public double TotalHatchTime;

    // 알이 없는 슬롯(Empty, Locked)은 상세 데이터를 저장하지 않음
    public bool ShouldSerializeStartTicks() => State == HatchState.Hatching;
    public bool ShouldSerializeEndTicks() => State == HatchState.Hatching;
    public bool ShouldSerializeTotalTime() => State == HatchState.Hatching;
}