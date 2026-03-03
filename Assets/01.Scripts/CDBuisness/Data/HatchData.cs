using System;
using System.Collections.Generic;

public class HatchData
{
    public List<HatchNestData> Nests = new();

    public void InitData(int _maxNestAmount, int _maxEggAmount, int _baseEggAmount)
    {
        Nests.Clear();
        for (int i = 0; i < _maxNestAmount; i++)
        {
            var nestData = new HatchNestData();
            nestData.InitNest(_maxEggAmount, _baseEggAmount);
            Nests.Add(nestData);
        }
    }
}
public class HatchNestData
{
    public List<HatchEggData> Eggs = new();

    public void InitNest(int _maxEggAmount, int _baseEggAmount)
    {
        Eggs.Clear();
        for (int i = 0; i < _maxEggAmount; i++)
        {
            var eggData = new HatchEggData();

            eggData.State = (i < _baseEggAmount) ? HatchState.Empty : HatchState.Locked;

            Eggs.Add(eggData);
        }
    }
}
public class HatchEggData
{
    public int EggId;
    public HatchState State;

    public DateTime StartTime;
    public float DurationSeconds;
}