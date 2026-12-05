    using System;

public static class EconomyBalance
{
    public const int Version = 2;
    public const int BoostCostPayouts = 10;
    public const double UpgradeCostGrowth = 1.18;
    public const double UpgradeIncomeGrowth = 1.12;
    private static readonly int[] DailyPayouts = { 30, 45, 60, 90, 120, 180, 300, 330, 360, 390, 420, 450, 480, 600, 660, 720, 780, 840, 900, 960, 1200, 1320, 1440, 1560, 1680, 1800, 1920, 2400, 2700, 3000, 3100, 3200, 3300, 3400, 3500, 3600, 3700, 3800, 3900, 4000, 4100, 4200, 4300, 4400, 4500, 4600, 4700, 4800, 4900, 5000, 5100, 5200, 5300, 5400, 5500, 5600, 5700, 5800, 5900, 6000, 6100, 6200, 6300, 6400, 6500, 6600, 6700, 6800, 6900, 7000, 7100, 7200, 7300, 7400, 7500, 7600, 7700, 7800, 7900, 8000, 8100, 8200, 8300, 8400, 8500, 8600, 8700, 8800, 8900, 9000, 9100, 9200, 9300, 9400, 9500, 9600, 9700, 9800, 9900, 10000 };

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
            UpgradeType.Pickaxe => 100L,
            UpgradeType.Glowe => 500L,
            UpgradeType.Cube => 2_500L,
            UpgradeType.Factory => 10_000L,
            UpgradeType.Laboratory => 50_000L,
            UpgradeType.Robot => 500_000L,
            UpgradeType.SpaceStation => 7_500_000L,
            UpgradeType.QuantumCore => 150_000_000L,
            UpgradeType.GalaxyGenerator => 4_000_000_000L,
            UpgradeType.BlackHole => 150_000_000_000L,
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
        int index = (int)Math.Max(1L, Math.Min(DailyPayouts.Length, day)) - 1;
        return Math.Max(1L, baseIncome) * DailyPayouts[index];
    }

    private static long Scale(long initial, double growth, int level)
    {
        double result = initial * Math.Pow(growth, Math.Max(0, (double)level - 1));

        return result >= long.MaxValue
            ? long.MaxValue
            : Math.Max(1L, (long)Math.Round(result));
    }
}
