using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CriticalUpgradesMenu : MonoBehaviour
{
    private GameObject _overlay;
    private GameObject _openButton;
    private AchievementsUI _achievements;
    private BoostsMenu _boosts;
    private DailyRewardsMenu _daily;
    private TMP_Text _chanceText, _multiplierText, _chanceLabel, _multiplierLabel;
    private Button _chanceButton, _multiplierButton;
    private static readonly Color Green = new Color(0.18f, 0.43f, 0.29f, 1);
    private static readonly Color TextColor = new Color(0.95f, 0.97f, 0.91f, 1);
    public bool IsOpen => _overlay != null && _overlay.activeSelf;

    private void Start()
    {
        _achievements = FindFirstObjectByType<AchievementsUI>();
        _boosts = GetComponent<BoostsMenu>();
        _daily = GetComponent<DailyRewardsMenu>();
        var root = new GameObject("CriticalUpgradesCanvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        root.GetComponent<Canvas>().sortingOrder = 20;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var open = MakeButton("OpenCritical", root.transform, new Vector2(1, 0), new Vector2(-880, 75),
            new Vector2(300, 90), "Critical", out _);
        _openButton = open.gameObject;
        open.onClick.AddListener(() => _overlay.SetActive(true));
        var overlay = MakeRect("CriticalOverlay", root.transform, Vector2.zero, Vector2.zero, Vector2.zero);
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        _overlay = overlay.gameObject;
        _overlay.AddComponent<Image>().color = new Color(0, 0, 0, 0.72f);
        var panel = MakeRect("CriticalPanel", _overlay.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1120, 780));
        panel.gameObject.AddComponent<Image>().color = new Color(0.075f, 0.14f, 0.11f, 1);
        MakeText("Title", panel, new Vector2(0, 300), new Vector2(900, 80), "CRITICAL UPGRADES", 52);
        var close = MakeButton("CloseCritical", panel, Vector2.one, new Vector2(-60, -60), new Vector2(80, 70), "X", out _);
        close.onClick.AddListener(() => _overlay.SetActive(false));
        _chanceText = MakeText("Chance", panel, new Vector2(0, 180), new Vector2(1000, 70), "", 34);
        _chanceButton = MakeButton("UpgradeChance", panel, new Vector2(0.5f, 0.5f), new Vector2(0, 90),
            new Vector2(850, 80), "", out _chanceLabel);
        _chanceButton.onClick.AddListener(() => GameManager.Instance.TryUpgradeCriticalChance());
        _multiplierText = MakeText("Multiplier", panel, new Vector2(0, -10), new Vector2(1000, 70), "", 34);
        _multiplierButton = MakeButton("UpgradeMultiplier", panel, new Vector2(0.5f, 0.5f), new Vector2(0, -100),
            new Vector2(850, 80), "", out _multiplierLabel);
        _multiplierButton.onClick.AddListener(() => GameManager.Instance.TryUpgradeCriticalMultiplier());
        var lucky = MakeText("LuckyInfo", panel, new Vector2(0, -245), new Vector2(1000, 150),
            "LUCKY CLICK x10\n0.1% chance on every click (1 in 1,000).\nLucky and critical multipliers do not stack.", 29);
        lucky.color = new Color(1, 0.8f, 0.15f, 1);
        _overlay.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_openButton == null) return;
        bool achievementsOpen = _achievements != null && _achievements.IsOpen;
        _openButton.SetActive(!achievementsOpen && !(_boosts != null && _boosts.IsOpen) && !(_daily != null && _daily.IsOpen));
        if (achievementsOpen) _overlay.SetActive(false);
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (game == null || _chanceText == null) return;
        bool chanceMax = game.CriticalChanceLevel >= ClickRules.MaxChanceLevel;
        bool multiplierMax = game.CriticalMultiplierLevel >= ClickRules.MaxMultiplierLevel;
        _chanceText.text = "Critical chance: " + (game.CriticalChance * 100).ToString("0") + "%"
            + (chanceMax ? "  |  MAX" : "  ->  " + ((game.CriticalChance + 0.02) * 100).ToString("0") + "%");
        _multiplierText.text = "Critical multiplier: x" + game.CriticalMultiplier
            + (multiplierMax ? "  |  MAX" : "  ->  x" + (game.CriticalMultiplier + 1));
        SetButton(_chanceButton, _chanceLabel, chanceMax, game.CriticalChanceCost, game.MainCurrency, "Upgrade chance +2%");
        SetButton(_multiplierButton, _multiplierLabel, multiplierMax, game.CriticalMultiplierCost, game.MainCurrency, "Upgrade multiplier");
    }

    private static void SetButton(Button button, TMP_Text label, bool max, long cost, long balance, string title)
    {
        button.interactable = !max && balance >= cost;
        button.GetComponent<Image>().color = button.interactable ? Green : new Color(0.35f, 0.35f, 0.35f, 1);
        label.text = max ? "MAX LEVEL" : title + "  |  " + NumberFormatter.FormatNumber(cost) + " coins";
    }
    private static RectTransform MakeRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text MakeText(string name, Transform parent, Vector2 position, Vector2 size, string value, int fontSize)
    {
        var rect = MakeRect(name, parent, new Vector2(0.5f, 0.5f), position, size);
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = TextColor;
        text.raycastTarget = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = Math.Max(16, fontSize - 8);
        text.fontSizeMax = fontSize;
        return text;
    }

    private static Button MakeButton(string name, Transform parent, Vector2 anchor, Vector2 position,
        Vector2 size, string label, out TMP_Text text)
    {
        var rect = MakeRect(name, parent, anchor, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = Green;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        text = MakeText("Label", rect, Vector2.zero, size - new Vector2(20, 8), label, 34);
        return button;
    }
}
