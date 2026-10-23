using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class DailyRewardsMenu : MonoBehaviour
{
    private GameObject _overlay;
    private GameObject _openButton;
    private AchievementsUI _achievements;
    private BoostsMenu _boosts;
    private CriticalUpgradesMenu _critical;
    private TMP_Text _openLabel;
    private TMP_Text _status;
    private TMP_Text _claimLabel;
    private Button _claim;
    private ScrollRect _daysScroll;
    private readonly TMP_Text[] _amounts = new TMP_Text[DailyRewardState.CycleLength];
    private readonly TMP_Text[] _states = new TMP_Text[DailyRewardState.CycleLength];
    private readonly Image[] _cards = new Image[DailyRewardState.CycleLength];
    private static readonly Color Green = new Color(0.18f, 0.43f, 0.29f, 1);
    private static readonly Color TextColor = new Color(0.95f, 0.97f, 0.91f, 1);
    public bool IsOpen => _overlay != null && _overlay.activeSelf;

    private void Start()
    {
        _achievements = FindFirstObjectByType<AchievementsUI>();
        _boosts = GetComponent<BoostsMenu>();
        _critical = GetComponent<CriticalUpgradesMenu>();
        var root = new GameObject("DailyRewardsCanvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var open = MakeButton("OpenDailyRewards", root.transform, new Vector2(1, 0),
            new Vector2(-540, 75), new Vector2(300, 90), "Daily Reward", out _openLabel);
        _openButton = open.gameObject;
        open.onClick.AddListener(() =>
        {
            _overlay.SetActive(true);
            Canvas.ForceUpdateCanvases();
            int day = GameManager.Instance != null ? GameManager.Instance.DailyRewardDay : 1;
            _daysScroll.horizontalNormalizedPosition = Mathf.Clamp01((day - 4f) / (DailyRewardState.CycleLength - 7f));
        });

        var overlayRect = MakeRect("DailyRewardsOverlay", root.transform, Vector2.zero, Vector2.zero, Vector2.zero);
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = overlayRect.offsetMax = Vector2.zero;
        _overlay = overlayRect.gameObject;
        _overlay.AddComponent<Image>().color = new Color(0, 0, 0, 0.72f);
        var panel = MakeRect("DailyRewardsPanel", _overlay.transform, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(1120, 780));
        panel.gameObject.AddComponent<Image>().color = new Color(0.075f, 0.14f, 0.11f, 1);
        MakeText("Title", panel, new Vector2(0, 305), new Vector2(900, 80), "DAILY REWARDS", 54);
        var close = MakeButton("CloseDailyRewards", panel, new Vector2(1, 1), new Vector2(-60, -60),
            new Vector2(80, 70), "X", out _);
        close.onClick.AddListener(() => _overlay.SetActive(false));
        MakeText("Description", panel, new Vector2(0, 215), new Vector2(1030, 100),
            "Claim once a day. Reach day " + DailyRewardState.CycleLength + " for the biggest reward!\nResets at 00:00 UTC. Miss a day and restart at day 1.", 29);
        var viewport = MakeRect("DaysViewport", panel, new Vector2(0.5f, 0.5f),
            new Vector2(0, 30), new Vector2(1008, 220));
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        viewport.gameObject.AddComponent<RectMask2D>();
        var content = MakeRect("DaysContent", viewport, new Vector2(0, 0.5f),
            Vector2.zero, new Vector2(DailyRewardState.CycleLength * 144, 220));
        content.pivot = new Vector2(0, 0.5f);
        _daysScroll = viewport.gameObject.AddComponent<ScrollRect>();
        _daysScroll.viewport = viewport;
        _daysScroll.content = content;
        _daysScroll.horizontal = true;
        _daysScroll.vertical = false;
        _daysScroll.movementType = ScrollRect.MovementType.Clamped;
        _daysScroll.scrollSensitivity = 144;
        for (int i = 0; i < DailyRewardState.CycleLength; i++)
        {
            var card = MakeRect("Day" + (i + 1), content, new Vector2(0, 0.5f),
                new Vector2(72 + i * 144, 0), new Vector2(132, 220));
            _cards[i] = card.gameObject.AddComponent<Image>();
            _cards[i].raycastTarget = false;
            MakeText("DayTitle", card, new Vector2(0, 72), new Vector2(124, 46), "DAY " + (i + 1), 27);
            _amounts[i] = MakeText("Coins", card, new Vector2(0, 5), new Vector2(124, 80), "", 29);
            _states[i] = MakeText("State", card, new Vector2(0, -73), new Vector2(124, 45), "", 21);
        }
        _status = MakeText("DailyStatus", panel, new Vector2(0, -150), new Vector2(1000, 70), "", 30);
        _claim = MakeButton("ClaimDailyReward", panel, new Vector2(0.5f, 0.5f),
            new Vector2(0, -265), new Vector2(800, 100), "Claim", out _claimLabel);
        _claim.onClick.AddListener(() => GameManager.Instance.TryClaimDailyReward());
        _overlay.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_openButton == null) return;
        bool achievementsOpen = _achievements != null && _achievements.IsOpen;
        bool boostsOpen = _boosts != null && _boosts.IsOpen;
        _openButton.SetActive(!achievementsOpen && !boostsOpen && !(_critical != null && _critical.IsOpen));
        if (achievementsOpen) _overlay.SetActive(false);
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (game == null || _openLabel == null) return;
        bool available = game.CanClaimDailyReward;
        int day = game.DailyRewardDay;
        _openLabel.text = available ? "Daily Reward !" : "Daily Reward";
        _claim.interactable = available;
        _claim.GetComponent<Image>().color = available ? Green : new Color(0.35f, 0.35f, 0.35f, 1);
        _claimLabel.text = available ? "Claim Day " + day + "  |  +" +
            NumberFormatter.FormatNumber(game.GetDailyRewardAmount(day)) + " coins" : "CLAIMED FOR TODAY";
        double seconds = Math.Ceiling(game.DailyRewardWaitSeconds);
        var wait = TimeSpan.FromSeconds(Math.Min(seconds, TimeSpan.MaxValue.TotalSeconds / 2));
        string countdown = ((long)wait.TotalHours).ToString("00") + ":" + wait.Minutes.ToString("00") + ":" + wait.Seconds.ToString("00");
        _status.text = available ? "Day " + day + " of " + DailyRewardState.CycleLength + "  |  Your reward is ready"
            : "Day " + day + " claimed  |  Next reward in " + countdown;
        for (int i = 0; i < DailyRewardState.CycleLength; i++)
        {
            bool claimed = i + 1 < day || (!available && i + 1 == day);
            bool today = available && i + 1 == day;
            _amounts[i].text = "+" + NumberFormatter.FormatNumber(game.GetDailyRewardAmount(i + 1)) + "\ncoins";
            _states[i].text = claimed ? "CLAIMED" : today ? "TODAY" : "LOCKED";
            _cards[i].color = today ? new Color(0.23f, 0.53f, 0.34f, 1)
                : claimed ? Green : new Color(0.12f, 0.22f, 0.17f, 1);
        }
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
