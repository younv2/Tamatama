using CD.Core;
using System;

public static class HatchUtil
{
    public static TimeSpan GetRemainTime(HatchEggData _eggData)
    {
        DateTime currentTime = TimeManager.Instance.GetRealTime();

        TimeSpan remaining = _eggData.EndTime - currentTime;
        return remaining.Ticks < 0 ? TimeSpan.Zero : remaining;
    }
    public static float GetProgress(HatchEggData _eggData)
    {
        DateTime currentTime = TimeManager.Instance.GetRealTime();

        if (currentTime >= _eggData.EndTime) 
            return 1f;

        double totalTicks = (_eggData.EndTime - _eggData.StartTime).Ticks;
        double passedTicks = (currentTime - _eggData.StartTime).Ticks;

        return (float)(passedTicks / totalTicks);
    }
}

