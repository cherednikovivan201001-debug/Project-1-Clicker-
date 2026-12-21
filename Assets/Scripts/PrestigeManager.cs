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

    private void RefreshPanel()
    {
        if (_prestigePointsText != null)
            _prestigePointsText.text = "Prestige Points: " + PrestigePoints;
        if (_prestigeBonusText != null)
            _prestigeBonusText.text = "Permanent Bonus: x" +
                IncomeMultiplier.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
    }

    public bool CanRebirth(long currentCoins)
    {
        return currentCoins >= 1000;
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