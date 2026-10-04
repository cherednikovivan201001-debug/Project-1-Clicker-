using UnityEngine;
using TMPro;
using System.Collections;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [SerializeField] private TMP_Text _achievementText;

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

        _clickLegendUnlocked = PlayerPrefs.GetInt(ClickChampionKey, 0) == 1;

        _clickLeaderUnlocked = PlayerPrefs.GetInt(ClickLeaderKey, 0) == 1;

        _clickChampionUnlocked = PlayerPrefs.GetInt(ClickChampionKey, 0) == 1;

        _clickHeroUnlocked = PlayerPrefs.GetInt(ClickHeroKey, 0) == 1;

        _clickHackerUnlocked = PlayerPrefs.GetInt(ClickHackerKey, 0) == 1;

        _clickDominatorUnlocked = PlayerPrefs.GetInt(ClickDominatorKey, 0) == 1;

        _clickOverlordUnlocked = PlayerPrefs.GetInt(ClickOverlordKey, 0) == 1;



        _achievementText.text = "";
    }

    public void CheckAchievements(int totalClicks)
    {
        Debug.Log("Checking achievement. Clicks: " + totalClicks);

        if (totalClicks >= 10 && !_firstStepsUnlocked)
        {
            _firstStepsUnlocked = true; 

            PlayerPrefs.SetInt(FirstStepsKey, 1);

            PlayerPrefs.Save();

            //Debug.Log("ACHIEVEMENT UNLOCKED: First Steps!");

            StartCoroutine(ShowAchievement("First Steps"));
        }
        if (totalClicks >= 20 && !_clickMasterUnlocked)
        {
            _clickMasterUnlocked = true;

            PlayerPrefs.SetInt(ClickMasterKey, 1);
            PlayerPrefs.Save();

            StartCoroutine(ShowAchievement("Click Master"));
        }
        if (totalClicks >= 30 && !_clickGodUnlocked)
        {
            _clickGodUnlocked = true;
            PlayerPrefs.SetInt(ClickGodKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click God"));
        }
        if (totalClicks >= 40 && !_clickLegendUnlocked)
        {
            _clickLegendUnlocked = true;
            PlayerPrefs.SetInt(ClickLegendKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Legend"));
        }
        if (totalClicks >= 50 && !_clickLeaderUnlocked)
        {
            _clickLeaderUnlocked = true;
            PlayerPrefs.SetInt(ClickLeaderKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Leader"));
        }
        if (totalClicks >= 60 && !_clickChampionUnlocked)
        {
            _clickChampionUnlocked = true;
            PlayerPrefs.SetInt(ClickChampionKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Champion"));
        }
        if (totalClicks >= 70 && !_clickHeroUnlocked)
        {
            _clickHeroUnlocked = true;
            PlayerPrefs.SetInt(ClickHeroKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Hero"));
        }
        if (totalClicks >= 80 && !_clickHackerUnlocked)
        {
            _clickHackerUnlocked = true;
            PlayerPrefs.SetInt(ClickHackerKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Hacker"));
        }
        if (totalClicks >= 90 && !_clickDominatorUnlocked)
        {
            _clickDominatorUnlocked = true;
            PlayerPrefs.SetInt(ClickDominatorKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Dominator"));
        }
        if (totalClicks >= 100 && !_clickOverlordUnlocked)
        {
            _clickOverlordUnlocked = true;
            PlayerPrefs.SetInt(ClickOverlordKey, 1);
            PlayerPrefs.Save();
            StartCoroutine(ShowAchievement("Click Overlord"));
        }

    }
    private IEnumerator ShowAchievement(string achievementName)
    {
        _achievementText.text = "ACHIEVEMENT UNLOCKED!\n" + achievementName;

        yield return new WaitForSeconds(2f);

        _achievementText.text = "";
    }

}
    


