// [2026-03-15] AI로 작성됨
using System;
using System.Collections.Generic;

[Serializable]
public class HatchData
{
    public List<HatchNestData> Nests = new();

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
    public List<HatchEggData> Eggs = new();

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
    public string ItemId; // 원본 아이템 ID
    public RaceType RaceType; // 종족
    public HatchState State;

    public DateTime StartTime;
    public DateTime EndTime;
    public double TotalHatchTime; // 부화에 걸린 총 시간 (초)
}