using System;

public static class EconomyBalance
{
    public const int Version = 2;
    public const int BoostCostPayouts = 10;
    public const double UpgradeCostGrowth = 1.18;
    public const double UpgradeIncomeGrowth = 1.12;
    private static readonly int[] DailyPayouts = { 30, 45, 60, 90, 120, 180, 300, 330, 360, 390, 420, 450, 480, 600, 660, 720, 780, 840, 900, 960, 1200, 1320, 1440, 1560, 1680, 1800, 1920, 2400, 2700, 3000, 3100, 3200, 3300, 3400, 3500, 3600, 3700, 3800, 3900, 4000, 4100, 4200, 4300, 4400, 4500, 4600, 4700, 4800, 4900, 5000, 5100, 5200, 5300, 5400, 5500, 5600, 5700, 5800, 5900, 6000, 6100, 6200, 6300, 6400, 6500, 6600, 6700, 6800, 6900, 7000, 7100, 7200, 7300, 7400, 7500, 7600, 7700, 7800, 7900, 8000, 8100, 8200, 8300, 8400, 8500, 8600, 8700, 8800, 8900, 9000, 9100, 9200, 9300, 9400, 9500, 9600, 9700, 9800, 9900, 10000 };

    public static int UpgradeCost(UpgradeType type, int level)
    {
        int initial = type == UpgradeType.Pickaxe ? 25 : type == UpgradeType.Glowe ? 75 : 600;
        return Scale(initial, UpgradeCostGrowth, level);
    }

    public static int UpgradeGain(UpgradeType type, int level)
    {
        int initial = type == UpgradeType.Pickaxe ? 5 : type == UpgradeType.Glowe ? 12 : 80;
        return Scale(initial, UpgradeIncomeGrowth, level);
    }

    public static int ClickPowerCost(int level)
    {
        return Scale(100, UpgradeCostGrowth, level);
    }

    public static int IncomeForLevels(int pickaxe, int glove, int cube)
    {
        long income = 1;
        int[] levels = { pickaxe, glove, cube };
        UpgradeType[] types = { UpgradeType.Pickaxe, UpgradeType.Glowe, UpgradeType.Cube };
        for (int type = 0; type < types.Length; type++)
        {
            for (int level = 1; level < levels[type]; level++)
            {
                income += UpgradeGain(types[type], level);
                if (income >= int.MaxValue) return int.MaxValue;
            }
        }
        return (int)income;
    }

    public static long DailyReward(int day, int baseIncome)
    {
        int index = Math.Max(1, Math.Min(DailyPayouts.Length, day)) - 1;
        return (long)Math.Max(1, baseIncome) * DailyPayouts[index];
    }

    private static int Scale(int initial, double growth, int level)
    {
        double result = initial * Math.Pow(growth, Math.Max(0, (double)level - 1));
        return result >= int.MaxValue ? int.MaxValue : Math.Max(1, (int)Math.Round(result));
    }
}
