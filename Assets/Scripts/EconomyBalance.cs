using System;

public static class EconomyBalance
{
    public const int Version = 2;
    public const int BoostCostPayouts = 10;
    public const double UpgradeCostGrowth = 1.18;
    public const double UpgradeIncomeGrowth = 1.12;
    private static readonly int[] DailyPayouts = { 30, 45, 60, 90, 120, 180, 300 };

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
        int index = Math.Max(1, Math.Min(7, day)) - 1;
        return (long)Math.Max(1, baseIncome) * DailyPayouts[index];
    }

    private static int Scale(int initial, double growth, int level)
    {
        double result = initial * Math.Pow(growth, Math.Max(0, (double)level - 1));
        return result >= int.MaxValue ? int.MaxValue : Math.Max(1, (int)Math.Round(result));
    }
}
