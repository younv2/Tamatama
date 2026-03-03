using System.Collections.Generic;

public class HatchData
{
    public List<HatchNestData> HatchNestDatas;
}
public class HatchNestData
{
    public List<HatchEggData> HatchEggDatas;
}
public class HatchEggData
{
    public HatchState State;
}