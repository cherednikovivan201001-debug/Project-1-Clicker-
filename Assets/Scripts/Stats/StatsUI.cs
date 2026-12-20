using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    private static readonly Color Ink = new Color32(240, 247, 249, 255);
    private static readonly Color Muted = new Color32(156, 179, 194, 255);
    private static readonly Color Mint = new Color32(113, 247, 198, 255);
    private static readonly Color Violet = new Color32(197, 179, 255, 255);

    [SerializeField] private GameObject _statsPanel;
    [SerializeField] private GameObject _mainMenuButtons;
    [SerializeField] private TMP_Text _totalClicksText;
    private static readonly Color Gold = new Color32(255, 201, 109, 255);
    private TMP_Text _goal;
    private RectTransform _progress;

    private RectTransform _layout;
    private TMP_FontAsset _font;
    private TMP_Text _clicks;
    private TMP_Text _time;
    private TMP_Text _bestStreak;
    private Button _back;
    private TMP_Text _heading;
    private readonly string[] _titles = { "Statistics", "Quests", "Records" };
    private readonly RectTransform[] _pages = new RectTransform[3];
    private readonly Image[] _tabs = new Image[3];
    private readonly TMP_Text[] _values = new TMP_Text[5];
    private readonly TMP_Text[] _status = new TMP_Text[StreakGoals.Targets.Length];
    private readonly RectTransform[] _bars = new RectTransform[StreakGoals.Targets.Length];

    private void SelectPage(int selected)
    {
        _heading.text = _titles[selected];
        for (int i = 0; i < _pages.Length; i++)
        {
            _pages[i].gameObject.SetActive(i == selected);
            _tabs[i].color = i == selected ? new Color32(36, 100, 86, 255) : new Color32(35, 46, 61, 255);
        }
    }

    private void RefreshPages(int best)
    {
        _values[0].text = best.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        string[] keys = { StreakGoals.ClickKey, StreakGoals.IncomeKey };
        for (int i = 0; i < keys.Length; i++)
        {
            long value = StreakGoals.Read(keys[i]);
            _values[i + 1].text = value > 0 ? NumberFormatter.FormatNumber(value) : "-";
        }
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        _values[3].text = GameManager.HighestBalance.ToString("N0", culture);
        _values[4].text = GameManager.LifetimeEarned.ToString("N0", culture);
        for (int i = 0; i < _status.Length; i++)
        {
            int target = StreakGoals.Targets[i];
            int count = Mathf.Min(best, target);
            _bars[i].sizeDelta = new Vector2(146f * count / target, 5);
            _status[i].text = i < StreakGoals.Paid ? "Paid" : count == target ? "Next click" : $"{count} / {target}";
            _status[i].color = count == target ? Mint : Ink;
        }
        SelectPage(0);
    }

    private void BuildPages()
    {
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            var tab = Fill(_layout, _titles[i], 77 + i * 111, 132, 105, 36, Ink);
            _tabs[i] = tab;
            tab.raycastTarget = true;
            var button = tab.gameObject.AddComponent<Button>();
            button.targetGraphic = tab;
            button.onClick.AddListener(() => SelectPage(index));
            Label(tab.rectTransform, i == 0 ? "Overview" : _titles[i], -50, 0, 100, 26, 15, Ink, FontStyles.Bold)
                .alignment = TextAlignmentOptions.Center;
            _pages[i] = CreateRect(_titles[i], _layout, 0, 0, 800, 450);
        }
        Label(_pages[1], "Keep clicks within 1 second. Each quest pays once, automatically.", -352, 65, 704, 26, 16, Muted);
        for (int i = 0; i < _status.Length; i++)
        {
            var row = Fill(_pages[1], "Quest " + i, 0, 22 - 43 * i, 704, 38, new Color32(21,32,43,255)).rectTransform;
            Label(row, StreakGoals.Targets[i] + " clicks", -333, 0, 118, 24, 17, Ink, FontStyles.Bold);
            var track = Fill(row, "Track", -129, 0, 146, 5, new Color32(55,70,86,255));
            _bars[i] = Fill(track.rectTransform, "Progress", -73, 0, 0, 5, Mint).rectTransform;
            _bars[i].pivot = new Vector2(0, .5f);
            _status[i] = Label(row, "", -33, 0, 121, 26, 15, Ink);
            Label(row, StreakGoals.Payouts[i] + "x passive income", 95, 0, 235, 26, 16, Gold, FontStyles.Bold)
                .alignment = TextAlignmentOptions.MidlineRight;
        }
        string[] names = { "Longest streak", "Biggest click", "Highest passive payout", "Highest balance", "Total earned" };
        string[] notes = { "Clicks in a row", "Includes critical hits and boosts", "Coins in a single payout", "Most coins held at once", "All credited coins, including coins spent" };
        Color[] accents = { Gold, Mint, Violet, Mint, Gold };
        for (int i = 0; i < names.Length; i++)
        {
            var row = Fill(_pages[2], names[i], 0, 51 - i * 50, 704, 46, new Color32(21,32,43,255)).rectTransform;
            Fill(row, "Accent", -350, 0, 3, 46, accents[i]);
            Label(row, names[i], -330, 9, 300, 21, 16, Ink, FontStyles.Bold);
            Label(row, notes[i], -330, -10, 305, 18, 12, Muted);
            _values[i] = Label(row, "", -12, 0, 340, 42, 29, accents[i], FontStyles.Bold);
            _values[i].alignment = TextAlignmentOptions.MidlineRight;
            _values[i].enableAutoSizing = true;
            _values[i].fontSizeMax = 29;
            _values[i].fontSizeMin = 11;
        }
    }
    private GameObject _previousSelection;

    public void OpenStats()
    {
        if (_statsPanel.activeSelf && _layout != null)
            return;

        if (_layout == null)
            BuildView();

        int clicks = PlayerPrefs.GetInt("total_clicks", 0);
        float seconds = Mathf.Max(0f, PlayerPrefs.GetFloat("total_play_time", 0f));
        int hours = Mathf.FloorToInt(seconds / 3600f);
        int minutes = Mathf.FloorToInt(seconds % 3600f / 60f);
        _clicks.text = clicks.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        _time.text = $"{hours}<size=42%> h</size>  {minutes:00}<size=42%> m</size>";

        int best = ClickStreakManager.SavedBest;
        RefreshPages(best);
        long target = best < 25 ? 25 : best < 50 ? 50 : (best / 100L + 1) * 100;
        _bestStreak.text = best.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        _goal.text = best < 25 ? "Reach 25 for x2 clicks" : $"Next streak goal: {target}";
        _progress.sizeDelta = new Vector2(290f * best / target, 6f);
        if (EventSystem.current != null)
            _previousSelection = EventSystem.current.currentSelectedGameObject;

        _mainMenuButtons.SetActive(false);
        _statsPanel.transform.SetAsLastSibling();
        _statsPanel.SetActive(true);
        FitLayout();
        _back.Select();
    }

    public void CloseStats()
    {
        _statsPanel.SetActive(false);
        _mainMenuButtons.SetActive(true);

        if (EventSystem.current != null && _previousSelection != null)
            EventSystem.current.SetSelectedGameObject(_previousSelection);
    }

    private void LateUpdate()
    {
        if (_layout != null && _statsPanel.activeInHierarchy)
            FitLayout();
    }

    private void FitLayout()
    {
        Rect available = ((RectTransform)_statsPanel.transform).rect;
        float scale = Mathf.Min(available.width / 800f, available.height / 450f);
        if (!Mathf.Approximately(_layout.localScale.x, scale))
            _layout.localScale = Vector3.one * scale;
    }

    private void BuildView()
    {
        var panel = (RectTransform)_statsPanel.transform;
        _font = _totalClicksText.font;
        foreach (Transform child in panel)
            child.gameObject.SetActive(false);

        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;

        var backdrop = _statsPanel.AddComponent<Image>();
        backdrop.color = new Color32(11, 17, 24, 255);

        _layout = CreateRect("Stats layout", panel, 0, 0, 800, 450);
        Fill(_layout, "Header accent", -349, 142, 4, 72, Mint);
        Label(_layout, "PLAYER PROFILE", -325, 165, 280, 24, 12, Mint, FontStyles.Bold)
            .characterSpacing = 4;
        _heading = Label(_layout, "Statistics", -325, 125, 345, 52, 49, Ink, FontStyles.Bold);
        Fill(_layout, "Header divider", 0, 88, 704, 1, new Color32(49, 65, 80, 255));

        BuildPages();
        _clicks = CreateCard(-180, "TOTAL CLICKS", "Lifetime clicks", Mint, false);
        _time = CreateCard(180, "PLAY TIME", "Total time in game", Violet, true);

        var record = Fill(_pages[0], "Streak record", 0, -140, 704, 66,
            new Color32(35, 32, 34, 255)).rectTransform;
        Fill(record, "Gold edge", -350, 0, 3, 66, Gold);
        Label(record, "BEST STREAK", -327, 10, 150, 22, 15, Gold, FontStyles.Bold).characterSpacing = 3;
        Label(record, "Clicks in a row", -327, -12, 145, 20, 14, Muted);
        _bestStreak = Label(record, "", -175, 0, 178, 48, 36, Ink, FontStyles.Bold);
        _bestStreak.enableAutoSizing = true;
        _bestStreak.fontSizeMin = 16;
        _bestStreak.fontSizeMax = 36;
        Fill(record, "Divider", 10, 0, 1, 36, new Color32(81, 74, 66, 255));
        _goal = Label(record, "", 37, 10, 295, 24, 15, Ink, FontStyles.Bold);
        var track = Fill(record, "Milestone track", 182, -13, 290, 6, new Color32(80, 70, 58, 255));
        _progress = Fill(track.rectTransform, "Personal best", -145, 0, 0, 6, Gold).rectTransform;
        _progress.pivot = new Vector2(0, 0.5f);
        Image backSurface = Fill(_layout, "Back to menu", -268, -198, 168, 36,
            new Color32(39, 59, 68, 255));
        backSurface.raycastTarget = true;
        _back = backSurface.gameObject.AddComponent<Button>();
        _back.targetGraphic = backSurface;
        var colors = _back.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.77f, 1f, 0.90f);
        colors.pressedColor = new Color(0.65f, 0.80f, 0.75f);
        colors.selectedColor = colors.highlightedColor;
        _back.colors = colors;
        _back.onClick.AddListener(CloseStats);
        Label(backSurface.rectTransform, "<   Back to menu", -69, 0, 145, 30, 15, Ink, FontStyles.Bold);
    }

    private TMP_Text CreateCard(float x, string title, string caption, Color accent, bool clock)
    {
        var border = Fill(_pages[0], title + " border", x, -12, 344, 168,
            new Color32(49, 65, 80, 255));
        var card = Fill(border.rectTransform, title + " card", 0, 0, 342, 166,
            new Color32(21, 32, 43, 255)).rectTransform;

        Fill(card, "Accent", -151, 82, 36, 2, accent);
        Label(card, title, -146, 48, 232, 24, 15, accent, FontStyles.Bold)
            .characterSpacing = 3;

        var icon = Fill(card, "Icon background", 132, 47, 31, 31,
            new Color32(40, 54, 69, 255)).rectTransform;
        if (clock)
        {
            Fill(icon, "Minute hand", 0, 3, 2, 9, accent);
            Fill(icon, "Hour hand", 4, -1, 9, 2, accent);
        }
        else
        {
            Fill(icon, "Short bar", -6, -4, 3, 7, accent);
            Fill(icon, "Medium bar", 0, -2, 3, 11, accent);
            Fill(icon, "Tall bar", 6, 0, 3, 15, accent);
        }

        Fill(card, "Caption divider", 0, -31, 294, 1, new Color32(49, 65, 80, 255));
        Label(card, caption, -146, -53, 292, 22, 15, Muted);
        var number = Label(card, "", -146, 6, 292, 62, 54, Ink, FontStyles.Bold);
        number.enableAutoSizing = true;
        number.fontSizeMin = 26;
        number.fontSizeMax = 54;
        return number;
    }

    private TMP_Text Label(RectTransform parent, string content, float left, float y, float width,
        float height, float size, Color color, FontStyles style = FontStyles.Normal)
    {
        var rect = CreateRect(content.Length > 0 ? content : "Value", parent, left + width / 2, y, width, height);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = _font;
        label.text = content;
        label.color = color;
        label.fontSize = size;
        label.fontStyle = style;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private static Image Fill(RectTransform parent, string name, float x, float y, float width, float height, Color color)
    {
        var image = CreateRect(name, parent, x, y, width, height).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform CreateRect(string name, RectTransform parent, float x, float y, float width, float height)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }
}
