using UnityEngine;
using TMPro;

public class AchievementsUI : MonoBehaviour
{
    [SerializeField] private GameObject _achievementsPanel;

    public bool IsOpen => _achievementsPanel != null && _achievementsPanel.activeInHierarchy;

    [SerializeField] private TMP_Text _firstStepsText;
    [SerializeField] private TMP_Text _clickMasterText;
    [SerializeField] private TMP_Text _clickGodText;
    [SerializeField] private TMP_Text _clickLegendText;
    [SerializeField] private TMP_Text _clickLeaderText;
    [SerializeField] private TMP_Text _clickChampionText;
    [SerializeField] private TMP_Text _clickHeroText;
    [SerializeField] private TMP_Text _clickHackerText;
    [SerializeField] private TMP_Text _clickDominatorText;
    [SerializeField] private TMP_Text _clickOverlordText;
    public void OpenPanel()
    {
        _achievementsPanel.SetActive(true);
        _achievementsPanel.transform.SetAsLastSibling();

        UpdateAchievements();
    }
    private void UpdateAchievements()
    {
        int clicks = PlayerPrefs.GetInt("total_clicks", 0);

        UpdateAchievementText(_firstStepsText, "First Steps", clicks, 10);
        UpdateAchievementText(_clickMasterText, "Click Master", clicks, 50);
        UpdateAchievementText(_clickGodText, "Click God", clicks, 250);
        UpdateAchievementText(_clickLegendText, "Click Legend", clicks, 500);
        UpdateAchievementText(_clickLeaderText, "Click Leader", clicks, 1000);

        UpdateAchievementText(_clickHeroText, "Click Hero", clicks, 1750);
        UpdateAchievementText(_clickHackerText, "Click Hacker", clicks, 2500);
        UpdateAchievementText(_clickChampionText, "Click Champion", clicks, 1250);
        UpdateAchievementText(_clickDominatorText, "Click Dominator", clicks, 5000);
        UpdateAchievementText(_clickOverlordText, "Click Overlord", clicks, 10000);
    }

    private void UpdateAchievementText(TMP_Text text, string achievementName, int clicks, int target)
    {
        if (clicks >= target)
        {
            text.text = achievementName + "\nUNLOCKED";
        }
        else
        {
            text.text = achievementName + "\n" + clicks + " / " + target + " clicks";
        }
    }
    public void ClosePanel()
    {
        _achievementsPanel.SetActive(false);
    }
}
