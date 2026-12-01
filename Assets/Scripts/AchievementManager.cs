using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [SerializeField] private TMP_Text _achievementText;

    [SerializeField] private Slider _achievementProgressBar;

    [SerializeField] private TMP_Text _nextAchievementText;

    [SerializeField] private TMP_Text _achievementProgressText;

    private bool _firstStepsUnlocked = false;

    private bool _clickMasterUnlocked = false;

    private bool _clickGodUnlocked = false;

    private bool _clickLegendUnlocked = false;

    private bool _clickLeaderUnlocked = false;

    private bool _clickChampionUnlocked = false;

    private bool _clickHeroUnlocked = false;

    private bool _clickHackerUnlocked = false;

    private bool _clickDominatorUnlocked = false;

    private bool _clickOverlordUnlocked = false;

    private const string FirstStepsKey = "first_steps_unlocked";

    private const string ClickMasterKey = "click_master_unlocked";

    private const string ClickGodKey = "click_god_unlocked";

    private const string ClickLegendKey = "click_legend_unlocked";

    private const string ClickLeaderKey = "click_leader_unlocked";

    private const string ClickChampionKey = "click_champion_unlocked";

    private const string ClickHeroKey = "click_hero_unlocked";

    private const string ClickHackerKey = "click_hacker_unlocked";

    private const string ClickDominatorKey = "click_dominator_unlocked";

    private const string ClickOverlordKey = "click_overlord_unlocked";

    private void Awake()
    {
        Instance = this;

        _firstStepsUnlocked = PlayerPrefs.GetInt(FirstStepsKey, 0) == 1;

        _clickMasterUnlocked = PlayerPrefs.GetInt(ClickMasterKey, 0) == 1;

        _clickGodUnlocked = PlayerPrefs.GetInt(ClickGodKey, 0) == 1;

        _clickLegendUnlocked = PlayerPrefs.GetInt(ClickLegendKey, 0) == 1;

        _clickLeaderUnlocked = PlayerPrefs.GetInt(ClickLeaderKey, 0) == 1;

        _clickChampionUnlocked = PlayerPrefs.GetInt(ClickChampionKey, 0) == 1;

        _clickHeroUnlocked = PlayerPrefs.GetInt(ClickHeroKey, 0) == 1;

        _clickHackerUnlocked = PlayerPrefs.GetInt(ClickHackerKey, 0) == 1;

        _clickDominatorUnlocked = PlayerPrefs.GetInt(ClickDominatorKey, 0) == 1;

        _clickOverlordUnlocked = PlayerPrefs.GetInt(ClickOverlordKey, 0) == 1;



        _achievementText.text = "";
        UpdateAchievementProgress(PlayerPrefs.GetInt("total_clicks", 0));
    }

    public void CheckAchievements(int totalClicks)
    {
        Debug.Log("Checking achievement. Clicks: " + totalClicks);
        UpdateAchievementProgress(totalClicks);

        if (totalClicks >= 10 && !_firstStepsUnlocked)
        {
            _firstStepsUnlocked = true;

            PlayerPrefs.SetInt(FirstStepsKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 50 && !_clickMasterUnlocked)
        {
            _clickMasterUnlocked = true;

            PlayerPrefs.SetInt(ClickMasterKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 250 && !_clickGodUnlocked)
        {
            _clickGodUnlocked = true;

            PlayerPrefs.SetInt(ClickGodKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 500 && !_clickLegendUnlocked)
        {
            _clickLegendUnlocked = true;

            PlayerPrefs.SetInt(ClickLegendKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 1000 && !_clickLeaderUnlocked)
        {
            _clickLeaderUnlocked = true;

            PlayerPrefs.SetInt(ClickLeaderKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 1250 && !_clickChampionUnlocked)
        {
            _clickChampionUnlocked = true;

            PlayerPrefs.SetInt(ClickChampionKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 1750 && !_clickHeroUnlocked)
        {
            _clickHeroUnlocked = true;

            PlayerPrefs.SetInt(ClickHeroKey, 1);
            PlayerPrefs.Save();
           
        }
        if (totalClicks >= 2500 && !_clickHackerUnlocked)
        {
            _clickHackerUnlocked = true;

            PlayerPrefs.SetInt(ClickHackerKey, 1);
            PlayerPrefs.Save();
            
        }
        if (totalClicks >= 5000 && !_clickDominatorUnlocked)
        {
            _clickDominatorUnlocked = true;

            PlayerPrefs.SetInt(ClickDominatorKey, 1);
            PlayerPrefs.Save();
           
        }
        if (totalClicks >= 10000 && !_clickOverlordUnlocked)
        {
            _clickOverlordUnlocked = true;

            PlayerPrefs.SetInt(ClickOverlordKey, 1);
            PlayerPrefs.Save();
            
        }

    }
    private IEnumerator ShowAchievement(string achievementName)
    {
        _achievementText.text = "ACHIEVEMENT UNLOCKED!\n" + achievementName;

        yield return new WaitForSeconds(2f);

        _achievementText.text = "";
    }

    private void UpdateAchievementProgress(int totalClicks)
    {
        if (_achievementProgressBar == null || _nextAchievementText == null || _achievementProgressText == null)
        {
            return;
        }

        totalClicks = Mathf.Max(0, totalClicks);
        int target;
        string achievementName;

        if (totalClicks < 10)
        {
            target = 10;
            achievementName = "First Steps";
        }
        else if (totalClicks < 50)
        {
            target = 50;
            achievementName = "Click Master";
        }
        else if (totalClicks < 250)
        {
            target = 250;
            achievementName = "Click God";
        }
        else if (totalClicks < 500)
        {
            target = 500;
            achievementName = "Click Legend";
        }
        else if (totalClicks < 1000)
        {
            target = 1000;
            achievementName = "Click Leader";
        }
        else if (totalClicks < 1250)
        {
            target = 1250;
            achievementName = "Click Champion";
        }
        else if (totalClicks < 1750)
        {
            target = 1750;
            achievementName = "Click Hero";
        }
        else if (totalClicks < 2500)
        {
            target = 2500;
            achievementName = "Click Hacker";
        }
        else if (totalClicks < 5000)
        {
            target = 5000;
            achievementName = "Click Dominator";
        }
        else if (totalClicks < 10000)
        {
            target = 10000;
            achievementName = "Click Overlord";
        }
        else
        {
            _achievementProgressBar.SetValueWithoutNotify(1f);
            _nextAchievementText.text = "All Achievements Completed!";
            _achievementProgressText.text = "10000 / 10000 (100%)";
            return;
        }

        float progress = (float)totalClicks / target;
        _achievementProgressBar.SetValueWithoutNotify(progress);
        _nextAchievementText.text = "Next: " + achievementName;
        _achievementProgressText.text = $"{totalClicks} / {target} ({totalClicks * 100 / target}%)";
    }

}



