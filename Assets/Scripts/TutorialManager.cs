using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject _tutorialPanel;
    [SerializeField] private TMP_Text _tutorialText;
    private const string Completed = "TutorialCompleted";
    private TMP_Text _next;
    private int _step;

    private readonly string[] _steps =
    {
        "Tap the coin to earn your first coins.",
        "Buy a pickaxe for 100 coins to start earning more every 2 seconds.",
        "Keep tapping! After 25 quick taps, each new tap pays double until the streak ends.",
        "Save 1B coins for your first rebirth. Coins and basic upgrades reset, but you keep a permanent +25% income bonus."
    };

    private void Start()
    {
        if (PlayerPrefs.GetInt(Completed, 0) == 1)
        {
            _tutorialPanel.SetActive(false);
            return;
        }

        var root = _tutorialPanel.transform;
        var canvas = root.GetComponentInChildren<Canvas>(true);
        var next = root.Find("NextButton");
        var skip = root.Find("SkipButton");
        if (!canvas || !next || !skip || !_tutorialText)
        {
            Debug.LogError("TutorialPanel is missing its canvas, text or buttons.", this);
            _tutorialPanel.SetActive(false);
            return;
        }

        canvas.sortingOrder = 100;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(900, 600);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var shade = Box(canvas.transform, "Tutorial backdrop", new Color(.015f,.025f,.07f,.78f));
        shade.anchorMin = Vector2.zero;
        shade.anchorMax = Vector2.one;
        shade.sizeDelta = Vector2.zero;
        var card = Box(shade, "Tutorial card", new Color(.08f,.12f,.22f));
        card.sizeDelta = new Vector2(720, 380);
        var accent = Box(card, "Accent", new Color(1f,.77f,.32f));
        accent.sizeDelta = new Vector2(720, 6);
        accent.anchoredPosition = new Vector2(0, 187);
        Place(_tutorialText, card, new Vector2(640, 214), new Vector2(0, 50), 32);
        _tutorialText.richText = true;
        _tutorialText.textWrappingMode = TextWrappingModes.Normal;
        _tutorialText.raycastTarget = false;
        ButtonLabel(skip, card, -174, new Color(.18f,.24f,.36f)).text = "Skip";
        _next = ButtonLabel(next, card, 174, new Color(.11f,.43f,.41f));
        ShowStep();
        _tutorialPanel.SetActive(true);
    }

    private static RectTransform Box(Transform parent, string title, Color color)
    {
        var image = new GameObject(title, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        return image.rectTransform;
    }

    private static void Place(TMP_Text text, Transform parent, Vector2 size, Vector2 position, float font)
    {
        var rect = text.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition3D = new Vector3(position.x, position.y, 0);
        rect.sizeDelta = size;
        text.margin = Vector4.zero;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.enableAutoSizing = true;
        text.fontSizeMin = 20;
        text.fontSizeMax = font;
    }

    private static TMP_Text ButtonLabel(Transform button, Transform card, float x, Color color)
    {
        var background = Box(card, button.name + " background", color);
        background.sizeDelta = new Vector2(312, 84);
        background.anchoredPosition = new Vector2(x, -114);
        var label = button.GetComponent<TMP_Text>();
        Place(label, background, background.sizeDelta, Vector2.zero, 30);
        label.raycastTarget = true;
        button.GetComponent<Button>().targetGraphic = background.GetComponent<Image>();
        return label;
    }

    private void ShowStep()
    {
        _tutorialText.text = $"<color=#FFCE68><b>STEP {_step + 1} / {_steps.Length}</b></color>\n\n{_steps[_step]}";
        _next.text = _step == _steps.Length - 1 ? "Play" : "Next";
    }

    public void NextStep()
    {
        if (++_step >= _steps.Length) SkipTutorial();
        else ShowStep();
    }

    public void SkipTutorial()
    {
        _tutorialPanel.SetActive(false);
        PlayerPrefs.SetInt(Completed, 1);
        PlayerPrefs.Save();
    }
}