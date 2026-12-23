    using System;

public static class EconomyBalance
{
    public const int Version = 3;
    public const int BoostCostPayouts = 10;
    public const double UpgradeCostGrowth = 1.18;
    public const double UpgradeIncomeGrowth = 1.12;
    public static long RebirthCost(int completed)
    {
        const long cap = 1_000_000_000_000_000_000L;
        long cost = 1_000_000_000L;
        for (int i = 0; i < completed && cost < cap; i++)
            cost = Math.Min(cap, i < 9 ? cost * 2 : cost + cost / 5 * 3);
        return cost;
    }

    public static long UpgradeCost(UpgradeType type, int level)
    {
        long baseCost = type switch
        {
            UpgradeType.Pickaxe => 100L,
            UpgradeType.Glowe => 2_500L,
            UpgradeType.Cube => 75_000L,
            UpgradeType.Factory => 2_500_000L,
            UpgradeType.Laboratory => 100_000_000L,
            UpgradeType.Robot => 5_000_000_000L,
            UpgradeType.SpaceStation => 250_000_000_000L,
            UpgradeType.QuantumCore => 15_000_000_000_000L,
            UpgradeType.GalaxyGenerator => 1_000_000_000_000_000L,
            UpgradeType.BlackHole => 100_000_000_000_000_000L,
            _ => 100L
        };

        return Scale(baseCost, UpgradeCostGrowth, level);
    }

    public static long UpgradeGain(UpgradeType type, int level)
    {
        long baseGain = type switch
        {
            UpgradeType.Pickaxe => 12L,
            UpgradeType.Glowe => 200L,
            UpgradeType.Cube => 3_000L,
            UpgradeType.Factory => 50_000L,
            UpgradeType.Laboratory => 1_000_000L,
            UpgradeType.Robot => 25_000_000L,
            UpgradeType.SpaceStation => 625_000_000L,
            UpgradeType.QuantumCore => 20_000_000_000L,
            UpgradeType.GalaxyGenerator => 750_000_000_000L,
            UpgradeType.BlackHole => 40_000_000_000_000L,
            _ => 100L
        };

        return Scale(baseGain, UpgradeIncomeGrowth, level);
    }

    public static long ClickPowerCost(int level)
    {
        return Scale(100L, UpgradeCostGrowth, level);
    }

    public static long IncomeForLevels(
        int pickaxe,
        int glove,
        int cube,
        int factory,
        int laboratory,
        int robot,
        int spaceStation,
        int quantumCore,
        int galaxyGenerator,
        int blackHole)
    {
        long income = 1;

        int[] levels =
        {
        pickaxe,
        glove,
        cube,
        factory,
        laboratory,
        robot,
        spaceStation,
        quantumCore,
        galaxyGenerator,
        blackHole
    };

        UpgradeType[] types =
        {
        UpgradeType.Pickaxe,
        UpgradeType.Glowe,
        UpgradeType.Cube,
        UpgradeType.Factory,
        UpgradeType.Laboratory,
        UpgradeType.Robot,
        UpgradeType.SpaceStation,
        UpgradeType.QuantumCore,
        UpgradeType.GalaxyGenerator,
        UpgradeType.BlackHole
    };

        for (int type = 0; type < types.Length; type++)
        {
            for (int level = 1; level < levels[type]; level++)
            {
                long gain = UpgradeGain(types[type], level);

                if (income > long.MaxValue - gain)
                    return long.MaxValue;

                income += gain;
            }
        }

        return income;
    }

    public static long DailyReward(long day, long baseIncome)
    {
        long payouts = 30 + 3 * (Math.Max(1L, Math.Min(100L, day)) - 1);
        return baseIncome > long.MaxValue / payouts ? long.MaxValue : Math.Max(1L, baseIncome) * payouts;
    }

    private static long Scale(long initial, double growth, int level)
    {
        double result = initial * Math.Pow(growth, Math.Max(0, (double)level - 1));

        return result >= long.MaxValue
            ? long.MaxValue
            : Math.Max(1L, (long)Math.Round(result));
    }
}
