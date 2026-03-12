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
    public int EggId;
    public HatchState State;

    public DateTime StartTime;
    public DateTime EndTime;
}