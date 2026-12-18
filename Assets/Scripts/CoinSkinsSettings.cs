using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinSkinsSettings : MonoBehaviour
{
    private const string CoinSkinKey = "SelectedCoinSkin";

    [SerializeField] private Button _goldButton;
    [SerializeField] private Button _diamondButton;
    [SerializeField] private Button _fireButton;
    [SerializeField] private Button _galaxyButton;

    private bool IsSkinUnlocked(CoinSkinType skinType)
    {
        int totalClicks = PlayerPrefs.GetInt("total_clicks", 0);

        return skinType switch
        {
            CoinSkinType.Default => true,
            CoinSkinType.Gold => totalClicks >= 1000,
            CoinSkinType.Diamond => totalClicks >= 10000,
            CoinSkinType.Fire => totalClicks >= 100000,
            CoinSkinType.Galaxy => totalClicks >= 500000,
            _ => false
        };
    }

    [SerializeField] private Sprite[] coins;
    [SerializeField] private RectTransform panel;
    [SerializeField] private CursorManager cursors;
    private SettingsPicker coinRow, cursorRow;
    private RectTransform canvas;

    private void Start()
    {

        canvas = (RectTransform)panel.parent;
        panel.anchoredPosition = Vector2.zero;
        Place("ThemeText", 0, 166);
        var coinHeader = Place("CoinSkinsPanel", 0, 16);
        var cursorHeader = Place("CursorSettings", 0, -134);
        Place("BackToMenuButton", 0, -290);
        Volume("MusicSlider", -166);
        Volume("SFXSlider", 166);
        coinRow = new SettingsPicker(coinHeader, coins);
        cursorRow = new SettingsPicker(cursorHeader, cursors: cursors);
        cursorRow.Select(Mathf.Clamp(PlayerPrefs.GetInt("SelectedCursor"), 0, 4));

        _goldButton.interactable = IsSkinUnlocked(CoinSkinType.Gold);
        _diamondButton.interactable = IsSkinUnlocked(CoinSkinType.Diamond);
        _fireButton.interactable = IsSkinUnlocked(CoinSkinType.Fire);
        _galaxyButton.interactable = IsSkinUnlocked(CoinSkinType.Galaxy);
        coinRow.Select(Mathf.Clamp(PlayerPrefs.GetInt(CoinSkinKey), 0, 4));
    }

    private RectTransform Place(string child, float x, float y)
    {
        var rect = (RectTransform)panel.Find(child);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    private void Volume(string child, float x)
    {
        var slider = Place(child, x, 235);
        slider.localScale = new Vector3(1.75f, 1.75f, 1);
        var title = slider.GetComponentInChildren<TextMeshProUGUI>(true);
        title.rectTransform.anchoredPosition = new Vector2(0, 26);
        title.rectTransform.sizeDelta = new Vector2(460, 60);
        title.alignment = TextAlignmentOptions.Center;
        title.raycastTarget = false;
    }

    private void LateUpdate()
    {
        if (!panel.gameObject.activeInHierarchy) return;
        float scale = Mathf.Min(canvas.rect.width / 710f, canvas.rect.height / 675f, 1.4f);
        panel.localScale = new Vector3(scale, scale, 1);
    }

    private void OnDestroy()
    {
        coinRow?.Dispose();
        cursorRow?.Dispose();
    }

    public void SetDefaultSkin()
    {
        SaveSkin(CoinSkinType.Default);
    }

    public void SetGoldSkin()
    {
        SaveSkin(CoinSkinType.Gold);
    }

    public void SetDiamondSkin()
    {
        SaveSkin(CoinSkinType.Diamond);
    }

    public void SetFireSkin()
    {
        SaveSkin(CoinSkinType.Fire);
    }

    public void SetGalaxySkin()
    {
        SaveSkin(CoinSkinType.Galaxy);
    }

    private void SaveSkin(CoinSkinType skinType)
    {
        if (!IsSkinUnlocked(skinType))
        {
            Debug.Log("Skin is locked: " + skinType);
            return;
        }

        PlayerPrefs.SetInt(CoinSkinKey, (int)skinType);
        PlayerPrefs.Save();
    }
}
