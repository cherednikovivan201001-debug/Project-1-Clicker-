using System;

public enum ClickKind { Normal, Critical, Lucky, SuperCritical }

public struct ClickResult
{
    public ClickKind Kind;
    public int Multiplier;
    public long Amount;
}

public static class ClickRules
{
    public const int MaxChanceLevel = 10;
    public const int MaxMultiplierLevel = 2;

    public const double LuckyChance = 0.001;

    public const double SuperCriticalChance = 0.01;
    public static double CriticalChance(int level) => 0.10 + Math.Max(0, Math.Min(MaxChanceLevel, level)) * 0.02;
    public static int CriticalMultiplier(int level) => 2 + Math.Max(0, Math.Min(MaxMultiplierLevel, level));
    public static long ChanceCost(int level, int power) => (long)Math.Ceiling(100 * Math.Pow(1.5, Math.Max(0, Math.Min(MaxChanceLevel, level))) * Math.Max(1, power / 5.0));
    public static long MultiplierCost(int level, int power) => (long)Math.Ceiling((level <= 0 ? 1000 : 5000) * Math.Max(1, power / 10.0));

    public static ClickResult Roll(int power, int chanceLevel, int multiplierLevel, double roll, long baseIncome = 0)
    {
        ClickKind kind = roll < LuckyChance ? ClickKind.Lucky
            : roll < LuckyChance + SuperCriticalChance ? ClickKind.SuperCritical
            : roll < LuckyChance + SuperCriticalChance + CriticalChance(chanceLevel) ? ClickKind.Critical
            : ClickKind.Normal;
        int multiplier = kind == ClickKind.Lucky ? 10
    : kind == ClickKind.SuperCritical ? 25
    : kind == ClickKind.Critical ? CriticalMultiplier(multiplierLevel)
    : 1;
        // Each power level adds 0.1% of one unboosted payout, capped at 5%.
        int units = Math.Min(50, Math.Max(1, power));
        baseIncome = Math.Max(0L, baseIncome);
        long share = baseIncome / 1000 * units + baseIncome % 1000 * units / 1000;
        long normal = 5L * Math.Max(1, power) + share;
        return new ClickResult { Kind = kind, Multiplier = multiplier, Amount = normal > long.MaxValue / multiplier ? long.MaxValue : normal * multiplier };
    }
}
