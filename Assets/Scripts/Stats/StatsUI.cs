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

    private RectTransform _layout;
    private TMP_FontAsset _font;
    private TMP_Text _clicks;
    private TMP_Text _time;
    private Button _back;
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
        Label(_layout, "Statistics", -325, 125, 430, 52, 49, Ink, FontStyles.Bold);
        Fill(_layout, "Header divider", 0, 88, 704, 1, new Color32(49, 65, 80, 255));

        _clicks = CreateCard(-180, "TOTAL CLICKS", "Clicks across all play sessions", Mint, false);
        _time = CreateCard(180, "PLAY TIME", "Time across all play sessions", Violet, true);

        Image backSurface = Fill(_layout, "Back to menu", -270, -160, 164, 44,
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
        Label(backSurface.rectTransform, "<   Back to menu", -66, 0, 132, 32, 16, Ink, FontStyles.Bold);
    }

    private TMP_Text CreateCard(float x, string title, string caption, Color accent, bool clock)
    {
        var border = Fill(_layout, title + " border", x, -12, 344, 168,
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
