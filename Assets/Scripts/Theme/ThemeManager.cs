using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    private const string ThemeKey = "UITheme";

    public UITheme CurrentTheme { get; private set; } = UITheme.Green;

    private void Awake()
    {
        Instance = this;

        int savedTheme = PlayerPrefs.GetInt(ThemeKey, 0);
        CurrentTheme = (UITheme)savedTheme;
    }

    private SettingsPicker picker;

    private void Start()
    {
        picker = SettingsPicker.Create(this);
        ApplyTheme();
    }

    public void SetTheme(UITheme theme)
    {
        CurrentTheme = theme;
        PlayerPrefs.SetInt(ThemeKey, (int)theme);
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
        return ColorFor(CurrentTheme);
    }

    internal static Color ColorFor(UITheme theme)
    {
        return theme switch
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
        picker?.Select((int)CurrentTheme);
        Color themeColor = GetThemeColor();

        ThemeElement[] elements = FindObjectsByType<ThemeElement>(
    FindObjectsInactive.Include,
    FindObjectsSortMode.None
);

        foreach (ThemeElement element in elements)
        {
            element.ApplyTheme(themeColor);
        }
    }

    private void OnDestroy()
    {
        picker?.Dispose();
    }
}

internal sealed class SettingsPicker
{
    private readonly Image[] frames = new Image[5];
    private readonly GameObject[] checks = new GameObject[5];
    private readonly Texture2D texture;
    private readonly Sprite rounded;

    public static SettingsPicker Create(ThemeManager manager)
    {
        foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var parent = button.transform.parent;
            if (parent == null || parent.name != "ThemeText" || button.gameObject.scene != manager.gameObject.scene)
                continue;

            return new SettingsPicker(parent);
        }
        return null;
    }

    public SettingsPicker(Transform header, Sprite[] coins = null, CursorManager cursors = null)
    {
        // One sliced sprite keeps the corners smooth at different card sizes.
        texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            float dx = Mathf.Max(0, Mathf.Abs(x - 15.5f) - 4);
            float dy = Mathf.Max(0, Mathf.Abs(y - 15.5f) - 4);
            float alpha = Mathf.Clamp01(12.5f - Mathf.Sqrt(dx * dx + dy * dy));
            texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
        }
        texture.Apply(false, true);
        rounded = Sprite.Create(texture, new Rect(0, 0, 32, 32), Vector2.one * .5f,
            100, 0, SpriteMeshType.FullRect, Vector4.one * 13);

        var title = header.GetComponent<TextMeshProUGUI>();
        if (coins != null)
        {
            title = header.gameObject.AddComponent<TextMeshProUGUI>();
            title.font = header.GetComponentInChildren<Button>(true).GetComponent<TextMeshProUGUI>().font;
            title.text = "COIN";
        }
        title.alignment = TextAlignmentOptions.Center;
        title.color = Color.white;
        title.rectTransform.sizeDelta = new Vector2(160, 42);
        title.fontSize = 25;
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 5;
        title.raycastTarget = false;
        var rule = new Color(1, 1, 1, .35f);
        Box(header, "Divider", -202, 0, 244, 2, rule);
        Box(header, "Divider", 202, 0, 244, 2, rule);

        foreach (var button in header.GetComponentsInChildren<Button>(true))
        {
            var label = button.GetComponent<TextMeshProUGUI>();
            if (!label) continue;
            string name = button.name;
            int i;
            if (coins != null && System.Enum.TryParse(name.Replace("Coin", ""), out CoinSkinType coin))
            {
                i = (int)coin;
                label.text = coin.ToString().ToUpperInvariant();
            }
            else if (cursors && System.Enum.TryParse(name.Replace("Cursor", ""), out CursorType cursor))
                i = (int)cursor;
            else if (System.Enum.TryParse(label.text.Trim(), true, out UITheme theme))
                i = (int)theme;
            else continue;
            var root = label.rectTransform;
            root.anchoredPosition = new Vector2((i - 2) * 132, -74);
            root.sizeDelta = new Vector2(120, 88);
            label.enabled = false;
            
            frames[i] = Box(root, "Selection", 0, 0, 120, 88, Color.white);
            frames[i].raycastTarget = true;
            var face = Box(root, "Card", 0, 0, 114, 82, new Color32(24, 30, 45, 255));
            button.targetGraphic = face;
            var colors = button.colors;
            colors.normalColor = colors.selectedColor = Color.white;
            colors.highlightedColor = Color.white * 1.6f;
            colors.pressedColor = Color.white * .7f;
            button.colors = colors;

            bool skin = coins != null || cursors != null;
            if (coins != null)
            {
                var icon = Box(root, "Coin", 0, 12, 53, 53, Color.white);
                icon.type = Image.Type.Simple;
                icon.sprite = coins[i];
                icon.preserveAspect = true;
            }
            else if (cursors)
            {
                var icon = new GameObject("Pointer", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                icon.gameObject.layer = root.gameObject.layer;
                icon.rectTransform.SetParent(root, false);
                icon.rectTransform.sizeDelta = new Vector2(54, 54);
                icon.rectTransform.anchoredPosition = new Vector2(0, 12);
                icon.texture = cursors.Preview((CursorType)i);
                icon.uvRect = new Rect(.12f, .12f, .76f, .76f);
                icon.raycastTarget = false;
            }
            else
                Box(root, "Preview", 0, 13, 102, 44, ThemeManager.ColorFor((UITheme)i));

            var mark = skin
                ? Box(root, "Selected", 41, 25, 26, 26, new Color32(16, 152, 115, 255))
                : Box(root, "Selected", 0, 13, 28, 28, new Color(0, 0, 0, .42f));
            checks[i] = mark.gameObject;
            if (skin) button.onClick.AddListener(() => Select(i));
            Box(mark.transform, "Tick", -4, -1, 9, 3, Color.white).rectTransform.localRotation = Quaternion.Euler(0, 0, -45);
            Box(mark.transform, "Tick", 3, 1, 15, 3, Color.white).rectTransform.localRotation = Quaternion.Euler(0, 0, 45);

            var caption = new GameObject("Caption", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            caption.gameObject.layer = root.gameObject.layer;
            caption.rectTransform.SetParent(root, false);
            caption.rectTransform.sizeDelta = new Vector2(110, 30);
            caption.rectTransform.anchoredPosition = new Vector2(0, -24);
            caption.font = label.font;
            caption.fontSize = 17;
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 11;
            caption.fontSizeMax = 17;
            caption.fontStyle = FontStyles.Bold;
            caption.alignment = TextAlignmentOptions.Center;
            caption.text = label.text;
            caption.raycastTarget = false;
        }
    }

    private Image Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.gameObject.layer = parent.gameObject.layer;
        image.rectTransform.SetParent(parent, false);
        image.rectTransform.sizeDelta = new Vector2(w, h);
        image.rectTransform.anchoredPosition = new Vector2(x, y);
        image.color = color;
        image.raycastTarget = false;
        if (h >= 26)
        {
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
        }
        return image;
    }

    public void Select(int theme)
    {
        for (int i = 0; i < frames.Length; i++)
        {
            if (frames[i] == null) continue;
            var root = frames[i].transform.parent;
            bool locked = !root.GetComponent<Button>().interactable;
            var badge = root.Find("Lock");
            if (locked && !badge)
            {
                var dark = new Color32(14, 19, 32, 255);
                var gold = new Color32(255, 204, 82, 255);
                badge = Box(root, "Lock", 41, 25, 26, 26, dark).transform;
                var arch = Box(badge, "Shackle", 0, 3, 12, 12, gold);
                arch.sprite = rounded;
                Box(badge, "Opening", 0, 2, 8, 10, dark).sprite = rounded;
                Box(badge, "Body", 0, -3, 14, 10, gold);
                Box(badge, "Keyhole", 0, -3, 2, 4, dark);
            }
            if (badge) badge.gameObject.SetActive(locked);
            bool selected = !locked && i == (int)theme;
            frames[i].color = selected ? Color.white : new Color32(59, 68, 87, 255);
            checks[i].SetActive(selected);
        }
    }

    public void Dispose()
    {
        Object.Destroy(rounded);
        Object.Destroy(texture);
    }
}
