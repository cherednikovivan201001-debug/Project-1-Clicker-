using UnityEngine;
using TMPro;

public class ClickStreakManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _streakText;


    public static ClickStreakManager Instance { get; private set; }

    private int _currentStreak = 0;
    private float _lastClickTime;
    private const float StreakTimeout = 1f;

    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (_currentStreak > 0 && Time.time - _lastClickTime > StreakTimeout)
        {
            _currentStreak = 0;
            _streakText.text = "STREAK: 0";
        }

    }

    public float GetStreakMultiplier()
    {
        if (_currentStreak >= 25)
        {
            return 2f;
        }

        return 1f;
    }

    public void RegisterClick()
    {
        if (Time.time - _lastClickTime <= StreakTimeout)
        {
            _currentStreak++;
        }
        else
        {
            _currentStreak = 1;
        }

        _lastClickTime = Time.time;

        _streakText.text = "STREAK: " + _currentStreak;

        AchievementManager.Instance?.CheckSecretStreak(_currentStreak);
    }
}