using System;

public sealed class IncomeBoostState
{
    public const int DurationSeconds = 60;
    public const int CooldownSeconds = 120;
    public long EndUtcTicks { get; private set; }

    public IncomeBoostState(long endUtcTicks = 0)
    {
        EndUtcTicks = endUtcTicks;
    }

    public double SecondsRemaining(DateTime utcNow)
    {
        return Math.Max(0, (EndUtcTicks - utcNow.Ticks) / (double)TimeSpan.TicksPerSecond);
    }

    public int Multiplier(DateTime utcNow) => SecondsRemaining(utcNow) > 0 ? 2 : 1;

    public long Payout(int baseIncome, DateTime utcNow) => (long)baseIncome * Multiplier(utcNow);

    public bool TryActivate(DateTime utcNow)
    {
        if (SecondsRemaining(utcNow) > 0 || CooldownRemaining(utcNow) > 0) return false;
        EndUtcTicks = utcNow.AddSeconds(DurationSeconds).Ticks;
        return true;
    }

    public double CooldownRemaining(DateTime utcNow)
    {
        if (EndUtcTicks == 0 || SecondsRemaining(utcNow) > 0) return 0;
        return Math.Max(0, (EndUtcTicks - utcNow.Ticks) / (double)TimeSpan.TicksPerSecond + CooldownSeconds);
    }

    public long BonusTicks(DateTime fromUtc, DateTime toUtc, double intervalSeconds)
    {
        if (intervalSeconds <= 0 || toUtc <= fromUtc || EndUtcTicks <= fromUtc.Ticks) return 0;
        long lastTick = Math.Min(toUtc.Ticks, EndUtcTicks - 1);
        return (long)Math.Floor((lastTick - fromUtc.Ticks) /
            (TimeSpan.TicksPerSecond * intervalSeconds));
    }
}
