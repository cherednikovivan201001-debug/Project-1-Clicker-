public static class NumberFormatter
{
    public static string FormatNumber(long number)
    {
        if (number >= 1_000_000_000_000_000_000)
            return (number / 1_000_000_000_000_000_000d).ToString("0.##") + "Qi";

        if (number >= 1_000_000_000_000_000)
            return (number / 1_000_000_000_000_000d).ToString("0.##") + "Qa";

        if (number >= 1_000_000_000_000)
            return (number / 1_000_000_000_000d).ToString("0.##") + "T";

        if (number >= 1_000_000_000)
            return (number / 1_000_000_000d).ToString("0.##") + "B";

        if (number >= 1_000_000)
            return (number / 1_000_000d).ToString("0.##") + "M";

        if (number >= 1_000)
            return (number / 1_000d).ToString("0.##") + "K";

        return number.ToString();
    }
}