using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BoostsMenu : MonoBehaviour
{
    private GameObject _overlay;
    private GameObject _openButton;
    private AchievementsUI _achievementsUI;
    private DailyRewardsMenu _dailyRewardsUI;
    private CriticalUpgradesMenu _criticalUI;
    public bool IsOpen => _overlay != null && _overlay.activeSelf;
    private TMP_Text _status;
    private TMP_Text _buyLabel;
    private TMP_Text _openLabel;
    private TMP_Text _income;
    private Button _buy;
    private Image _buyImage;
    private readonly Color _green = new Color(0.18f, 0.43f, 0.29f, 1f);

    private void Start()
    {
        var root = new GameObject("BoostsCanvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var open = MakeButton("OpenBoosts", root.transform, new Vector2(1, 0),
            new Vector2(-200, 75), new Vector2(300, 90), "Boosts", out _openLabel);
        open.onClick.AddListener(() => _overlay.SetActive(true));
        _openButton = open.gameObject;
        _achievementsUI = FindFirstObjectByType<AchievementsUI>();
        _dailyRewardsUI = GetComponent<DailyRewardsMenu>();
        _criticalUI = GetComponent<CriticalUpgradesMenu>();

        _overlay = MakeRect("BoostsOverlay", root.transform, Vector2.zero, Vector2.zero, Vector2.zero).gameObject;
        var overlayRect = (RectTransform)_overlay.transform;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        _overlay.AddComponent<Image>().color = new Color(0, 0, 0, 0.72f);

        var panel = MakeRect("BoostsPanel", _overlay.transform, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(900, 700));
        panel.gameObject.AddComponent<Image>().color = new Color(0.075f, 0.14f, 0.11f, 1);
        MakeText("Title", panel, new Vector2(0, 275), new Vector2(650, 85), "BOOSTS", 58);
        var close = MakeButton("CloseBoosts", panel, new Vector2(1, 1), new Vector2(-60, -60),
            new Vector2(80, 70), "X", out _);
        close.onClick.AddListener(() => _overlay.SetActive(false));
        MakeText("BoostTitle", panel, new Vector2(0, 155), new Vector2(780, 80), "2x INCOME BOOST", 46);
        MakeText("Description", panel, new Vector2(0, 55), new Vector2(780, 100),
            "Double passive income for 60 seconds.\nThen a 2-minute cooldown. Click power stays the same.", 30);
        _income = MakeText("IncomePreview", panel, new Vector2(0, -50), new Vector2(800, 70), "", 32);
        _status = MakeText("BoostStatus", panel, new Vector2(0, -130), new Vector2(800, 70), "", 34);
        _buy = MakeButton("ActivateBoost", panel, new Vector2(0.5f, 0.5f),
            new Vector2(0, -245), new Vector2(720, 100), "", out _buyLabel);
        _buyImage = _buy.GetComponent<Image>();
        _buy.onClick.AddListener(() => GameManager.Instance.TryBuyIncomeBoost());
        _overlay.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_openButton == null) return;
        bool achievementsOpen = _achievementsUI != null && _achievementsUI.IsOpen;
        bool dailyOpen = _dailyRewardsUI != null && _dailyRewardsUI.IsOpen;
        _openButton.SetActive(!achievementsOpen && !dailyOpen && !(_criticalUI != null && _criticalUI.IsOpen));
        if (achievementsOpen) _overlay.SetActive(false);
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (game == null || _openLabel == null) return;
        int seconds = Mathf.CeilToInt((float)game.IncomeBoostSecondsRemaining);
        string timer = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        bool active = seconds > 0;
        int cooldown = Mathf.CeilToInt((float)game.IncomeBoostCooldownRemaining);
        bool coolingDown = cooldown > 0;
        string cooldownTimer = (cooldown / 60).ToString("00") + ":" + (cooldown % 60).ToString("00");
        bool affordable = game.MainCurrency >= game.IncomeBoostCost;
        _openLabel.text = active ? "Boosts  2x " + timer : "Boosts";
        _status.text = active ? "ACTIVE  |  " + timer + " remaining"
            : coolingDown ? "Cooldown  |  " + cooldownTimer
            : affordable ? "Ready  |  Cost: 10 normal payouts" : "Not enough coins  |  Cost: 10 normal payouts";
        _income.text = "Income: " + NumberFormatter.FormatNumber(game.BaseIncome) + " -> " +
            NumberFormatter.FormatNumber((long)game.BaseIncome * 2) + $" / {game.IncomeIntervalSeconds:0.#}s";
        if (active) _income.text = "Active x2: +" + NumberFormatter.FormatNumber(game.CurrentIncome)
            + $" / {game.IncomeIntervalSeconds:0.#}s";
        _buy.interactable = !active && !coolingDown && affordable;
        _buyImage.color = _buy.interactable ? _green : new Color(0.35f, 0.35f, 0.35f, 1);
        _buyLabel.text = active ? "BOOST ACTIVE" : coolingDown ? "READY IN " + cooldownTimer
            : "Activate  |  " + NumberFormatter.FormatNumber(game.IncomeBoostCost) + " coins";
    }

    private RectTransform MakeRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private TMP_Text MakeText(string name, Transform parent, Vector2 position, Vector2 size, string value, int fontSize)
    {
        var rect = MakeRect(name, parent, new Vector2(0.5f, 0.5f), position, size);
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.95f, 0.97f, 0.91f, 1);
        text.raycastTarget = false;
        return text;
    }

    private Button MakeButton(string name, Transform parent, Vector2 anchor, Vector2 position,
        Vector2 size, string label, out TMP_Text text)
    {
        var rect = MakeRect(name, parent, anchor, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = _green;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        text = MakeText("Label", rect, Vector2.zero, size - new Vector2(20, 8), label, 34);
        text.enableAutoSizing = true;
        text.fontSizeMin = 22;
        text.fontSizeMax = 34;
        return button;
    }
}
