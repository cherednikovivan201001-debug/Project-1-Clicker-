using System;

public sealed class DailyRewardState
{
    public const int CycleLength = 100;

    public long LastClaimDayUtcTicks { get; private set; }
    public int Streak { get; private set; }

    public DailyRewardState(long lastClaimDayUtcTicks = 0, int streak = 0)
    {
        if (lastClaimDayUtcTicks > 0 && lastClaimDayUtcTicks <= DateTime.MaxValue.Ticks)
            LastClaimDayUtcTicks = new DateTime(lastClaimDayUtcTicks, DateTimeKind.Utc).Date.Ticks;
        Streak = LastClaimDayUtcTicks == 0 ? 0 : Math.Max(1, Math.Min(CycleLength, streak));
    }

    public bool CanClaim(DateTime utcNow)
    {
        return LastClaimDayUtcTicks == 0 || utcNow.Date.Ticks > LastClaimDayUtcTicks;
    }

    public int RewardDay(DateTime utcNow)
    {
        if (!CanClaim(utcNow)) return Math.Max(1, Streak);
        bool consecutive = utcNow.Date.Ticks - LastClaimDayUtcTicks == TimeSpan.TicksPerDay;
        return consecutive ? Streak % CycleLength + 1 : 1;
    }

    public bool TryClaim(DateTime utcNow, out int rewardDay)
    {
        rewardDay = 0;
        if (!CanClaim(utcNow)) return false;
        rewardDay = RewardDay(utcNow);
        Streak = rewardDay;
        LastClaimDayUtcTicks = utcNow.Date.Ticks;
        return true;
    }

    public double SecondsUntilNextClaim(DateTime utcNow)
    {
        if (CanClaim(utcNow)) return 0;
        double nextTicks = (double)LastClaimDayUtcTicks + TimeSpan.TicksPerDay;
        return Math.Max(0, (nextTicks - utcNow.Ticks) / TimeSpan.TicksPerSecond);
    }
}
