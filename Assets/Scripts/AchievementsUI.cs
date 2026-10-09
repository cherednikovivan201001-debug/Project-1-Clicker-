using UnityEngine;
using TMPro;

public class AchievementsUI : MonoBehaviour
{
    [SerializeField] private GameObject _achievementsPanel;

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
        int clicks = GameManager.Instance.TotalClicks;

        if (clicks >= 10)
        {
           _firstStepsText.text = "First Steps\nUNLOCKED";
        }
        else
        {
           _firstStepsText.text = "First Steps\n" + clicks + " / 10 clicks";
        }

        _clickMasterText.text =
          "Click Master\n" +
           Mathf.Min(clicks, 50) +
           " / 50 clicks";

        _clickGodText.text =
           "Click God\n" +
            Mathf.Min(clicks, 250) +
           " / 250 clicks";

        _clickLegendText.text =
           "Click Legend\n" +
           Mathf.Min(clicks, 500) +
           " / 500 clicks";

        _clickLeaderText.text =
           "Click Leader\n" +
           Mathf.Min(clicks, 1000) +
           " / 1000 clicks";

        _clickChampionText.text =
           "Click Champion\n" +
           Mathf.Min(clicks, 1250) +
           " / 1250 clicks";

        _clickHeroText.text =
            "Click Hero\n" +
            Mathf.Min(clicks, 1750) +
            " / 1750 clicks";

        _clickHackerText.text =
            "Click Hacker\n" +
            Mathf.Min(clicks, 2500) +
            " / 2500 clicks";

        _clickDominatorText.text =
            "Click Dominator\n" +
            Mathf.Min(clicks, 5000) +
            " / 5000 clicks";

        _clickOverlordText.text =
            "Click Overlord\n" +
            Mathf.Min(clicks, 10000) +
            " / 10000 clicks";
    }
    public void ClosePanel()
    {
        _achievementsPanel.SetActive(false);
    }
}