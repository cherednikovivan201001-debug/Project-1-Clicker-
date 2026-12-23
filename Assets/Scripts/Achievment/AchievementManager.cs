using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [SerializeField] private TMP_Text _achievementText;
    [SerializeField] private Slider _achievementProgressBar;
    [SerializeField] private TMP_Text _nextAchievementText;
    [SerializeField] private TMP_Text _achievementProgressText;

    internal readonly struct Achievement
    {
        public readonly string Name;
        public readonly int Target;

        public Achievement(string name, int target)
        {
            Name = name;
            Target = target;
        }
    }

    internal static IReadOnlyList<Achievement> Milestones { get; } = Array.AsReadOnly(new[]
    {
        new Achievement("First Steps", 10),
        new Achievement("Click Master", 50),
        new Achievement("Click God", 250),
        new Achievement("Click Legend", 500),
        new Achievement("Click Leader", 1000),
        new Achievement("Click Champion", 1250),
        new Achievement("Click Hero", 1750),
        new Achievement("Click Hacker", 2500),
        new Achievement("Click Dominator", 5000),
        new Achievement("Click Overlord", 10000),
        new Achievement("Click Titan", 25000),
        new Achievement("Click Emperor", 50000),
        new Achievement("Click Immortal", 100000),
        new Achievement("Click Machine", 250000),
        new Achievement("Clicker Legend", 500000),
        new Achievement("Click Millionaire", 1000000),
        new Achievement("Click Master Supreme", 2500000),
        new Achievement("Ultimate Clicker", 5000000),
    });

    private readonly Queue<string> _notifications = new Queue<string>();
    private Coroutine _notificationRoutine;

    public int TotalClicks { get; private set; }

    public bool SecretStreakUnlocked { get; private set; }

    public bool FirstRebirthUnlocked { get; private set; }

    public event Action ProgressChanged;

    internal bool IsUnlocked(Achievement achievement) => TotalClicks >= achievement.Target;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        SecretStreakUnlocked = PlayerPrefs.GetInt("SecretStreakUnlocked", 0) == 1;

        FirstRebirthUnlocked = PlayerPrefs.GetInt("FirstRebirthUnlocked", 0) == 1;

        if (_achievementText != null)
        {
            _achievementText.text = string.Empty;
            _achievementText.raycastTarget = false; 
        }

        int rebirthCount = PlayerPrefs.GetInt("RebirthCount", 0);

        if (rebirthCount > 0 && !FirstRebirthUnlocked)
        {
            CheckFirstRebirth();
        }
    }

    internal void LoadProgress(int totalClicks)
    {
        UpdateProgress(totalClicks, showNotifications: false);
    }

    public void CheckAchievements(int totalClicks)
    {
        UpdateProgress(totalClicks, showNotifications: true);
    }

    private void UpdateProgress(int totalClicks, bool showNotifications)
    {
        int previousClicks = TotalClicks;
        TotalClicks = Mathf.Max(0, totalClicks);
        bool canNotify = showNotifications && isActiveAndEnabled && _achievementText != null;

        int next = 0;
        while (next < Milestones.Count && IsUnlocked(Milestones[next]))
        {
            Achievement achievement = Milestones[next];
            if (canNotify && previousClicks < achievement.Target)
                _notifications.Enqueue(achievement.Name);

            next++;
        }

        UpdateProgressBar(next);
        ProgressChanged?.Invoke();

        if (_notificationRoutine == null && _notifications.Count > 0)
            _notificationRoutine = StartCoroutine(ShowNotifications());
    }

    private void UpdateProgressBar(int next)
    {
        bool completed = next == Milestones.Count;
        Achievement achievement = Milestones[completed ? Milestones.Count - 1 : next];
        int progress = completed ? achievement.Target : TotalClicks;

        if (_achievementProgressBar != null)
            _achievementProgressBar.SetValueWithoutNotify((float)progress / achievement.Target);

        if (_nextAchievementText != null)
            _nextAchievementText.text = completed ? "All Achievements Completed!" : "Next: " + achievement.Name;

        if (_achievementProgressText != null)
            _achievementProgressText.text = $"{progress} / {achievement.Target} ({progress * 100 / achievement.Target}%)";
    }

    public void CheckSecretStreak(int streak)
    {
        if (SecretStreakUnlocked || streak < 100)
            return;

        SecretStreakUnlocked = true;
        PlayerPrefs.SetInt("SecretStreakUnlocked", 1);
        PlayerPrefs.Save();

        _notifications.Enqueue("Combo Master");

        if (_notificationRoutine == null)
            _notificationRoutine = StartCoroutine(ShowNotifications());
    }

    public void CheckFirstRebirth()
    {
        if (FirstRebirthUnlocked)
        {
            return;
        }

        FirstRebirthUnlocked = true;

        PlayerPrefs.SetInt("FirstRebirthUnlocked", 1);
        PlayerPrefs.Save();

        _notifications.Enqueue("First Rebirth");

        if (_notificationRoutine == null)
        {
            _notificationRoutine = StartCoroutine(ShowNotifications());
        }
    }

    private IEnumerator ShowNotifications()
    {
        _achievementText.transform.SetAsLastSibling();
        while (_notifications.Count > 0 && _achievementText != null)
        {
            _achievementText.text = "ACHIEVEMENT UNLOCKED!\n" + _notifications.Dequeue();
            yield return new WaitForSecondsRealtime(2f);
        }

        _notifications.Clear();
        if (_achievementText != null)
            _achievementText.text = string.Empty;
        _notificationRoutine = null;
    }

    private void OnDisable()
    {
        if (_notificationRoutine != null)
            StopCoroutine(_notificationRoutine);
        _notificationRoutine = null;
        _notifications.Clear();

        if (Instance == this && _achievementText != null)
            _achievementText.text = string.Empty;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
