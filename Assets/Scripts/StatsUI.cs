using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private GameObject _statsPanel;
    [SerializeField] private GameObject _mainMenuButtons;

    [SerializeField] private TMP_Text _totalClicksText;
    [SerializeField] private TMP_Text _playTimeText;

    public void OpenStats()
    {
        Debug.Log("OPEN STATS BEFORE: " + _statsPanel.activeSelf);

        _mainMenuButtons.SetActive(false);
        _statsPanel.SetActive(true);

        Debug.Log("SAVED CLICKS: " + PlayerPrefs.GetInt("total_clicks", 0));

        int totalClicks = PlayerPrefs.GetInt("total_clicks", 0);
        float totalSeconds = PlayerPrefs.GetFloat("total_play_time", 0f);

        int hours = Mathf.FloorToInt(totalSeconds / 3600f);
        int minutes = Mathf.FloorToInt((totalSeconds % 3600f) / 60f);

        _totalClicksText.text = "Total Clicks: " + totalClicks;
        _playTimeText.text =
            "Play Time: " + hours + "h " + minutes.ToString("00") + "m";
    }

    public void CloseStats()
    {
        _statsPanel.SetActive(false);
        _mainMenuButtons.SetActive(true);
    }
}