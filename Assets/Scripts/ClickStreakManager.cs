using UnityEngine;
using TMPro;

public class ClickStreakManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _streakText;

    public static ClickStreakManager Instance { get; private set; }

    private int _currentStreak = 0;

    public int BestStreak { get; private set; }

    private const string RecordKey = "BestStreak";
    private bool _recordChanged;

    public static int SavedBest => Mathf.Max(PlayerPrefs.GetInt(RecordKey, 0),
        PlayerPrefs.GetInt("SecretStreakUnlocked", 0) == 1 ? 100 : 0);

    private void FlushRecord()
    {
        if (!_recordChanged) return;
        PlayerPrefs.Save();
        _recordChanged = false;
    }

    private void OnDisable() => FlushRecord();

    private void OnApplicationPause(bool paused)
    {
        if (paused) FlushRecord();
    }

    private float _messageUntil;
    public void ShowReward(long coins)
    {
        if (_streakText == null) return;
        _messageUntil = Time.time + 1.6f;
        _streakText.text = "<color=#FFCF78>Quest complete  +" + NumberFormatter.FormatNumber(coins) + "</color>";
    }

    private void RefreshCounter()
    {
        if (_streakText == null || Time.time < _messageUntil) return;
        int next = StreakGoals.Next(_currentStreak);
        string goal = next > 0 ? " / " + next : "";
        _streakText.text = "STREAK  " + _currentStreak + goal + (_currentStreak >= 25 ? "  x2" : "");
    }

    private float _lastClickTime;

    private const float StreakTimeout = 1f;

    private void Awake()
    {
        Instance = this;

        BestStreak = SavedBest;
        if (_streakText != null)
        {
            _streakText.raycastTarget = false;
            _streakText.rectTransform.sizeDelta = new Vector2(520, 52);
            _streakText.rectTransform.anchoredPosition += new Vector2(160, 0);
            _streakText.textWrappingMode = TextWrappingModes.NoWrap;
            _streakText.enableAutoSizing = true;
            _streakText.fontSizeMax = 34;
            RefreshCounter();
        }
    }
    private void Update()
    {
        if (_messageUntil > 0 && Time.time >= _messageUntil)
        {
            _messageUntil = 0;
            RefreshCounter();
        }
        if (_currentStreak > 0 && Time.time - _lastClickTime > StreakTimeout)
        {
            _currentStreak = 0;
            FlushRecord();
            RefreshCounter();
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

        if (_currentStreak > BestStreak)
        {
            BestStreak = _currentStreak;
            PlayerPrefs.SetInt(RecordKey, BestStreak);
            _recordChanged = true;
        }

        RefreshCounter();

        AchievementManager.Instance?.CheckSecretStreak(_currentStreak);
    }
}
public static class StreakGoals
{
    public static readonly int[] Targets = { 10, 25, 50, 100, 250 };
    public static readonly int[] Payouts = { 30, 90, 300, 900, 3600 };
    private static readonly int[] PreviousPayouts = { 2, 5, 10, 20, 50 };
    public const string UpdatedKey = "streak_rewards_v2_paid";
    public const string PaidKey = "streak_paid_count";
    public const string ClickKey = "record_click";
    public const string IncomeKey = "record_payout";
    public const string BalanceKey = "record_balance";
    public static int Paid => Mathf.Clamp(PlayerPrefs.GetInt(PaidKey, 0), 0, Targets.Length);

    public static int Next(int current)
    {
        for (int i = Paid; i < Targets.Length; i++)
            if (Targets[i] > current) return Targets[i];
        return 0;
    }

    public static long Read(string key) =>
        long.TryParse(PlayerPrefs.GetString(key, "0"), out long value) ? value : 0;

    public static void Track(string key, long value)
    {
        if (value > Read(key)) PlayerPrefs.SetString(key, value.ToString());
    }

    public static long Reward(int best, long income, int paid, out int completed)
    {
        completed = paid;
        long units = 0;
        // Pay only the missing units for quests already rewarded under the old schedule.
        if (paid > 0 && PlayerPrefs.GetInt(UpdatedKey, 0) == 0)
            for (int i = 0; i < paid; i++)
                units += Payouts[i] - PreviousPayouts[i];
        while (completed < Targets.Length && best >= Targets[completed])
            units += Payouts[completed++];
        if (units == 0 || income <= 0) return 0;
        return income > long.MaxValue / units ? long.MaxValue : units * income;
    }
}