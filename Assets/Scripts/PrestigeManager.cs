using UnityEngine;
using TMPro;

public class PrestigeManager : MonoBehaviour
{
    public static PrestigeManager Instance { get; private set; }

    public int PrestigePoints { get; private set; }

    public int RebirthCount { get; private set; }

    public float IncomeMultiplier => 1f + PrestigePoints * 0.25f;

    [SerializeField] private GameObject _prestigePanel;
    [SerializeField] private TMP_Text _prestigePointsText;
    [SerializeField] private TMP_Text _prestigeBonusText;
    [SerializeField] private TMP_Text _prestigeRequirementText;
    [SerializeField] private GameObject _confirmRebirthPanel;

    private void Awake()
    {
        Instance = this;

        PrestigePoints = PlayerPrefs.GetInt("PrestigePoints", 0);
        RebirthCount = PlayerPrefs.GetInt("RebirthCount", 0);

        RefreshPanel();
    }

    private float _nextRefresh;
    private long _lastCoins = -1;

    private void Update()
    {
        if (!_prestigeRequirementText || !_prestigeRequirementText.isActiveAndEnabled ||
            !GameManager.Instance || Time.unscaledTime < _nextRefresh) return;
        _nextRefresh = Time.unscaledTime + 0.2f;
        if (_lastCoins != GameManager.Instance.MainCurrency) RefreshRequirement();
    }

    private void RefreshRequirement()
    {
        if (!_prestigeRequirementText || !GameManager.Instance) return;
        _lastCoins = GameManager.Instance.MainCurrency;
        long cost = RebirthCost;
        _prestigeRequirementText.enableAutoSizing = true;
        _prestigeRequirementText.fontSizeMin = 14;
        _prestigeRequirementText.text = CanRebirth(_lastCoins) ? "READY  |  +1 Prestige Point" :
            $"{NumberFormatter.FormatNumber(_lastCoins)} / {NumberFormatter.FormatNumber(cost)}  |  {NumberFormatter.FormatNumber(cost - _lastCoins)} left";
    }

    private void RefreshPanel()
    {
        string price = NumberFormatter.FormatNumber(RebirthCost);
        RefreshRequirement();

        if (_confirmRebirthPanel != null)
        {
            var label = _confirmRebirthPanel.transform.Find("ConfirmText")?.GetComponent<TMP_Text>();
            if (label != null)
                label.text = $"Rebirth? +1 point (+25% income)\nRequires {price} coins.\nCoins, upgrades and locations reset. Crit stays.";
        }

        if (_prestigePointsText != null)
            _prestigePointsText.text = "Prestige Points: " + PrestigePoints;
        if (_prestigeBonusText != null)
            _prestigeBonusText.text = "Permanent Bonus: x" +
                IncomeMultiplier.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
    }

    public long RebirthCost => EconomyBalance.RebirthCost(RebirthCount);

    public bool CanRebirth(long currentCoins)
    {
        return currentCoins >= RebirthCost;
    }   

    public int CalculatePrestigePoints(long currentCoins)
    {
        if (!CanRebirth(currentCoins))
        {
            return 0;
        }

        return 1;
    }

    public void DoRebirth(long currentCoins)
    {
        var game = GameManager.Instance;
        if (game == null || currentCoins != game.MainCurrency) return;

        int pointsToAdd = CalculatePrestigePoints(currentCoins);

        if (pointsToAdd <= 0)
        {
            return;
        }

        PrestigePoints += pointsToAdd;
        RebirthCount++;

        AchievementManager.Instance?.CheckFirstRebirth();

        PlayerPrefs.SetInt("PrestigePoints", PrestigePoints);
        PlayerPrefs.SetInt("RebirthCount", RebirthCount);

        game.ResetForRebirth();
        RefreshPanel();
    }

    public void ClosePrestige()
    {
        _prestigePanel.SetActive(false);
    }

    public void OpenConfirmRebirth()
    {
        RefreshRequirement();
        if (GameManager.Instance && CanRebirth(GameManager.Instance.MainCurrency))
            _confirmRebirthPanel.SetActive(true);
    }

    public void CancelRebirth()
    {
        _confirmRebirthPanel.SetActive(false);
    }

    public void ConfirmRebirth()
    {
        _confirmRebirthPanel.SetActive(false);
        RebirthFromButton();
    }

    public void RebirthFromButton()
    {
        if (GameManager.Instance == null)
        {
            return;
        }
        DoRebirth(GameManager.Instance.MainCurrency);  
    }      
 }