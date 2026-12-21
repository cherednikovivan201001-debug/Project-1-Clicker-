using UnityEngine;
using TMPro;

public class PrestigeManager : MonoBehaviour
{
    public static PrestigeManager Instance { get; private set; }

    public int PrestigePoints { get; private set; }

    public int RebirthCount { get; private set; }

    public float IncomeMultiplier { get; private set; } = 1f;

    [SerializeField] private GameObject _prestigePanel;
    [SerializeField] private TMP_Text _prestigePointsText;
    [SerializeField] private TMP_Text _prestigeBonusText;
    [SerializeField] private TMP_Text _prestigeRequirementText;

    private void Awake()
    {
        Instance = this;

        PrestigePoints = PlayerPrefs.GetInt("PrestigePoints", 0);
        RebirthCount = PlayerPrefs.GetInt("RebirthCount", 0);

        IncomeMultiplier = 1f + PrestigePoints * 0.25f;
    }

    public bool CanRebirth(long currentCoins)
    {
        return currentCoins >= 1_000_000_000_000_000;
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
        int pointsToAdd = CalculatePrestigePoints(currentCoins);

        if (pointsToAdd <= 0)
        {
            return;
        }

        PrestigePoints += pointsToAdd;
        RebirthCount++;

        PlayerPrefs.SetInt("PrestigePoints", PrestigePoints);
        PlayerPrefs.SetInt("RebirthCount", RebirthCount);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetForRebirth();
        }

        PlayerPrefs.Save();
    }

    public void OpenPrestige()
    {
        _prestigePanel.SetActive(true);

        _prestigePointsText.text = "Prestige Points: " + PrestigePoints;
        _prestigeBonusText.text = "Permanent Bonus: x" + IncomeMultiplier.ToString("0.00");
        _prestigeRequirementText.text = "Requires: 1 Qa Coins";
    }

    public void ClosePrestige()
    {
        _prestigePanel.SetActive(false);
    }
}