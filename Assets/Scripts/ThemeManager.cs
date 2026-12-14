using UnityEngine;
using UnityEngine.UI;

public enum UITheme
{
    Green,
    Blue,
    Purple,
    Red,
    Orange
}

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance { get; private set; }

    public UITheme CurrentTheme { get; private set; } = UITheme.Green;

    [SerializeField] private Image[] _themeImages;

    private void Awake()
    {
        Instance = this;
    }

    public void SetTheme(UITheme theme)
    {
        CurrentTheme = theme;
        ApplyTheme();
    }

    public void SetGreenTheme()
    {
        SetTheme(UITheme.Green);
    }

    public void SetBlueTheme()
    {
        SetTheme(UITheme.Blue);
    }

    public void SetPurpleTheme()
    {
        SetTheme(UITheme.Purple);
    }

    public void SetRedTheme()
    {
        SetTheme(UITheme.Red);
    }

    public void SetOrangeTheme()
    {
        SetTheme(UITheme.Orange);
    }

    public Color GetThemeColor()
    {
        return CurrentTheme switch
        {
            UITheme.Green => new Color(0.12f, 0.65f, 0.25f),
            UITheme.Blue => new Color(0.10f, 0.45f, 0.90f),
            UITheme.Purple => new Color(0.55f, 0.20f, 0.85f),
            UITheme.Red => new Color(0.85f, 0.15f, 0.15f),
            UITheme.Orange => new Color(1.00f, 0.45f, 0.10f),
            _ => Color.white
        };
    }

    private void ApplyTheme()
    {
        Color themeColor = GetThemeColor();

        foreach (Image image in _themeImages)
        {
            image.color = themeColor;
        }
    }
}