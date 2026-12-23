
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;


[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{

    public enum BuyMode
    {
        X1,
        X10,
        Max
    }


    public BuyMode CurrentBuyMode = BuyMode.X1;

    public void SetBuyMode(BuyMode mode)
    {
        CurrentBuyMode = mode;
    }
    public static GameManager Instance { get; private set; }

    //private int GetUpgradeLevel = 1;

    public Dictionary<UpgradeType, long> _Upgradescosts =
    new Dictionary<UpgradeType, long>()
    {
    {UpgradeType.Pickaxe, 25L },
    {UpgradeType.Glowe, 75L },
    {UpgradeType.Cube, 600L },
    {UpgradeType.Factory, 1L },
    {UpgradeType.Laboratory, 1L },
    {UpgradeType.Robot, 1L },
    {UpgradeType.SpaceStation, 1L },
    {UpgradeType.QuantumCore, 1L },
    {UpgradeType.GalaxyGenerator, 1L },
    {UpgradeType.BlackHole, 1L }
    };

    public Dictionary<UpgradeType, int> _UpgradeLevels = new Dictionary<UpgradeType, int>()
{
    {UpgradeType.Pickaxe, 1},
    {UpgradeType.Glowe, 1},
    {UpgradeType.Cube, 1},
    {UpgradeType.Factory, 1},
    {UpgradeType.Laboratory, 1},
    {UpgradeType.Robot, 1},
    {UpgradeType.SpaceStation, 1},
    {UpgradeType.QuantumCore, 1},
    {UpgradeType.GalaxyGenerator, 1},
    {UpgradeType.BlackHole, 1},
};


    private long _mainCurrency = 0;
    private decimal _earned;
    private const string EarnedKey = "lifetime_coins_earned";
    private static readonly System.Globalization.CultureInfo Invariant = System.Globalization.CultureInfo.InvariantCulture;

    public static long HighestBalance => System.Math.Max(StreakGoals.Read(StreakGoals.BalanceKey),
        PlayerPrefs.GetString(CurrencyKey, "").Length > 0 ? StreakGoals.Read(CurrencyKey) : PlayerPrefs.GetInt(CurrencyKey, 0));

    public static decimal LifetimeEarned
    {
        get
        {
            decimal.TryParse(PlayerPrefs.GetString(EarnedKey, "0"), System.Globalization.NumberStyles.Integer,
                Invariant, out decimal saved);
            return System.Math.Max(saved, (decimal)HighestBalance);
        }
    }

    private const int InitialClickPower = 1;
    private int _clickPower = InitialClickPower;
    public int ClickPower => _clickPower;

    private const string CriticalChanceLevelKey = "critical_chance_level";
    private const string CriticalMultiplierLevelKey = "critical_multiplier_level";
    private int _criticalChanceLevel;
    private int _criticalMultiplierLevel;
    public int CriticalChanceLevel => _criticalChanceLevel;
    public int CriticalMultiplierLevel => _criticalMultiplierLevel;
    public double CriticalChance => ClickRules.CriticalChance(_criticalChanceLevel);
    public int CriticalMultiplier => ClickRules.CriticalMultiplier(_criticalMultiplierLevel);
    public long CriticalChanceCost => ClickRules.ChanceCost(_criticalChanceLevel, ClickPower);
    public long CriticalMultiplierCost => ClickRules.MultiplierCost(_criticalMultiplierLevel, ClickPower);

    public bool TryUpgradeCriticalChance()
    {
        if (!_loaded || _criticalChanceLevel >= ClickRules.MaxChanceLevel || _mainCurrency < CriticalChanceCost) return false;
        _mainCurrency -= CriticalChanceCost;
        _criticalChanceLevel++;
        SaveData();
        return true;
    }

    public bool TryUpgradeCriticalMultiplier()
    {
        if (!_loaded || _criticalMultiplierLevel >= ClickRules.MaxMultiplierLevel || _mainCurrency < CriticalMultiplierCost) return false;
        _mainCurrency -= CriticalMultiplierCost;
        _criticalMultiplierLevel++;
        SaveData();
        return true;
    }

    public ClickResult PerformClick(double roll)
    {
        var result = ClickRules.Roll(
            ClickPower,
            _criticalChanceLevel,
            _criticalMultiplierLevel,
            roll,
            BaseIncome
        );

        double locationMultiplier = 1.0;

        if (LocationManager.Instance != null)
        {
            locationMultiplier = LocationManager.Instance.GetLocationMultiplier();
        }

        double amount = result.Amount * locationMultiplier;
        if (PrestigeManager.Instance != null)
            amount *= PrestigeManager.Instance.IncomeMultiplier;
        if (ClickStreakManager.Instance != null)
            amount *= ClickStreakManager.Instance.GetStreakMultiplier();

        long finalAmount = amount >= long.MaxValue ? long.MaxValue : (long)amount;
        CreditCurrency(finalAmount);
        StreakGoals.Track(StreakGoals.ClickKey, finalAmount);

        RegisterClick();
        var streak = ClickStreakManager.Instance;
        if (streak != null && _loaded)
        {
            long reward = StreakGoals.Reward(streak.BestStreak, CurrentIncome, StreakGoals.Paid, out int completed);
            if (reward > 0 && _mainCurrency < long.MaxValue)
            {
                long granted = System.Math.Min(reward, long.MaxValue - _mainCurrency);
                CreditCurrency(granted);
                PlayerPrefs.SetInt(StreakGoals.PaidKey, completed);
                PlayerPrefs.SetInt(StreakGoals.UpdatedKey, 1);
                SaveData();
                streak.ShowReward(granted);
            }
        }

        return new ClickResult
        {
            Kind = result.Kind,
            Multiplier = result.Multiplier,
            Amount = finalAmount
        };
    }

    public long MainCurrency => _mainCurrency;
        
    // Passive income comes from the ten production upgrades.
    private long _currentIncome = 1;

    private int _totalClicks = 0;

    private float _totalPlayTime = 0f;

    public float TotalPlayTime => _totalPlayTime;

    private long _clickPowerCost = 100;

    public long ClickPowerCost => _clickPowerCost;

    public int   TotalClicks => _totalClicks;

    private const string IncomeBoostEndKey = "income_boost_end_utc_ticks";

    private const string DailyClaimDayKey = "daily_claim_day_utc_ticks";

    private const string DailyStreakKey = "daily_reward_streak";

    private const string EconomyVersionKey = "economy_balance_version";

    private IncomeBoostState _incomeBoost = new IncomeBoostState();

    private DailyRewardState _dailyReward = new DailyRewardState();

    public long BaseIncome => _currentIncome;
    public double IncomeBoostSecondsRemaining => _incomeBoost.SecondsRemaining(System.DateTime.UtcNow);
    public double IncomeBoostCooldownRemaining => _incomeBoost.CooldownRemaining(System.DateTime.UtcNow);
    public long IncomeBoostCost => BaseIncome * EconomyBalance.BoostCostPayouts;
    public int IncomeMultiplier => _incomeBoost.Multiplier(System.DateTime.UtcNow);
    public float IncomeIntervalSeconds => _timeToDo;
    public long CurrentIncome
    {
        get
        {
            long income = _incomeBoost.Payout(BaseIncome, System.DateTime.UtcNow);

            if (LocationManager.Instance != null)
            {
                income = (long)(income * LocationManager.Instance.GetLocationMultiplier());
            }

            return PrestigeManager.Instance == null ? income :
                (long)(income * PrestigeManager.Instance.IncomeMultiplier);
        }
    }
    public bool CanClaimDailyReward => _dailyReward.CanClaim(System.DateTime.UtcNow);
    public int DailyRewardDay => _dailyReward.RewardDay(System.DateTime.UtcNow);
    public double DailyRewardWaitSeconds => _dailyReward.SecondsUntilNextClaim(System.DateTime.UtcNow);
    public bool IsClickPowerMaxed => _clickPower == int.MaxValue || _clickPowerLevel == int.MaxValue;

    public long GetDailyRewardAmount(long day)
    {
        return EconomyBalance.DailyReward(day, BaseIncome);
    }

    public bool TryClaimDailyReward()
    {
        if (!_loaded || !_dailyReward.TryClaim(System.DateTime.UtcNow, out int day)) return false;
        CreditCurrency(GetDailyRewardAmount(day));
        SaveData();
        return true;
    }

    public bool TryBuyIncomeBoost()
    {
        var now = System.DateTime.UtcNow;
        if (!_loaded || _mainCurrency < IncomeBoostCost || !_incomeBoost.TryActivate(now)) return false;
        _mainCurrency -= IncomeBoostCost;
        SaveData();
        return true;
    }

    private void Start()
    {
        AchievementManager.Instance?.LoadProgress(_totalClicks);

        gameObject.AddComponent<BoostsMenu>();
        gameObject.AddComponent<DailyRewardsMenu>();
        gameObject.AddComponent<CriticalUpgradesMenu>();
    }

    public const string PickaxeLvlKey = "PickaxeLvl";

    public const string GloweLvlKey = "GloweLvl";

    public const string CubeLvlKey = "CubeLvl";

    public const string FactoryLvlKey = "FactoryLvl";

    public const string LaboratoryLvlKey = "LaboratoryLvl";

    public const string RobotLvlKey = "RobotLvl";

    public const string SpaceStationLvlKey = "SpaceStationLvl";

    public const string QuantumCoreLvlKey = "QuantumCoreLvl";

    public const string GalaxyGeneratorLvlKey = "GalaxyGeneratorLvl";

    public const string BlackHoleLvlKey = "BlackHoleLvl";

    private const string CurrencyKey = "main_currency";

    private const string CurrentIncomeKey = "current_income";

    private const string GetUpgradeLevelsKey = "upgrade_levels";

    private const string PickaxeCostKey = "pickaxe_costs";

    private const string GloweCostKey = "glowe_costs";

    private const string CubeCostKey = "cube_costs";

    private const string LastSaveTimeKey = "last_save_time";

    private const string TotalClicksKey = "total_clicks";

    private const string ClickPowerKey = "click_power";

    private const string ClickPowerCostKey = "click_power_cost";

    private const string ClickPowerLevelKey = "click_power_level";

    private const string TotalPlayTimeKey = "total_play_time";

    private float _timer;
    private float _saveTimer;
    private bool _loaded;
    private const float AutoSaveInterval = 30f;

    private static readonly string[] BackupIntKeys =
    {
        CurrentIncomeKey, PickaxeLvlKey, GloweLvlKey, CubeLvlKey,
        TotalClicksKey, ClickPowerKey, ClickPowerCostKey, ClickPowerLevelKey,
        PickaxeCostKey, GloweCostKey, CubeCostKey,
        "first_steps_unlocked", "click_master_unlocked", "click_god_unlocked",
        "click_legend_unlocked", "click_leader_unlocked", "click_champion_unlocked",
        "click_hero_unlocked", "click_hacker_unlocked", "click_dominator_unlocked",
        "click_overlord_unlocked", DailyStreakKey, EconomyVersionKey,
        CriticalChanceLevelKey, CriticalMultiplierLevelKey,
        FactoryLvlKey, LaboratoryLvlKey, RobotLvlKey, SpaceStationLvlKey,
        QuantumCoreLvlKey, GalaxyGeneratorLvlKey, BlackHoleLvlKey,
        "desert_unlocked", "ice_world_unlocked", "volcano_unlocked", "space_unlocked",
        "current_location", "BestStreak", StreakGoals.PaidKey, StreakGoals.UpdatedKey, "TutorialCompleted"
    };

    [System.Serializable]
    private class SaveBackup
    {
        public int version = 5;
        public int prestigePoints;
        public int rebirthCount;
        public string currency;
        public string lifetimeEarned;
        public string highestBalance;
        public string lastSaveTime;
        public string incomeBoostEndUtcTicks;
        public string dailyClaimDayUtcTicks;
        public int[] values;
    }

    [SerializeField] private float _timeToDo = 2f;

    [SerializeField] public UpgradeType _upgradeManager;


    private int _clickPowerLevel = 1;
    public int ClickPowerLevel => _clickPowerLevel;

    public void UpgradeClickPower()
    {
        if (IsClickPowerMaxed) return;
        if (_mainCurrency < _clickPowerCost)
        {
            MessageUI.Instance?.ShownotEnoughMoney();
            return;
        }

        _mainCurrency -= _clickPowerCost;

        _clickPower++;

        _clickPowerLevel++;

        _clickPowerCost = EconomyBalance.ClickPowerCost(_clickPowerLevel);

        AudioManager.Instance?.PlayUpgrade();

        SaveData();
    }

    public int GetUpgradeLevel(UpgradeType type)
    {
        return _UpgradeLevels[type];
    }

    private void Awake()
    {
        Debug.Log("Program awaked");

        Debug.Log("SAVE PATH: " + Application.persistentDataPath);

        Instance = this;

        RepairSave();
        LoadData();

        _earned = System.Math.Max(LifetimeEarned, (decimal)_mainCurrency);
        StreakGoals.Track(StreakGoals.BalanceKey, _mainCurrency);
        CalculateOfflineIncome();

        _loaded = true;

        SaveData();
    }

    private void Update()
    {
        _totalPlayTime += Time.unscaledDeltaTime;

        _saveTimer += Time.unscaledDeltaTime;
        if (_saveTimer >= AutoSaveInterval)
        {
            SaveData();
        }

        _timer += Time.deltaTime;
        if (_timer > _timeToDo)
        {
            AddCurrency();
            _timer = 0;
        }
    }

    
    private void OnDestroy()
    {
        if (Instance != this || !_loaded) return;
        SaveData();
        Instance = null;
    }

    public void OnApplicationQuit()
    {
        SaveData();
    }

    public void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveData();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SaveData();
        }
    }

    public void AddCurrency()
    {
        long payout = CurrentIncome;

        StreakGoals.Track(StreakGoals.IncomeKey, payout);
        CreditCurrency(payout);


    }

    public void AddCurrency(long amount)
    {
        CreditCurrency(amount);
    }

    private void CreditCurrency(long amount)
    {
        if (amount <= 0) return;
        long credited = System.Math.Min(amount, long.MaxValue - System.Math.Max(0L, _mainCurrency));
        if (credited <= 0) return;
        _mainCurrency += credited;
        _earned = System.Math.Min(_earned, decimal.MaxValue - credited) + credited;
        StreakGoals.Track(StreakGoals.BalanceKey, _mainCurrency);
    }
    internal void PayForLocation(long cost)
    {
        SpendCurrency(cost);
        SaveData();
    }

    public void SpendCurrency(long currency)
    {
        _mainCurrency -= currency;
    }

    public bool IsUpgradeMaxed(UpgradeType type)
    {
        return _UpgradeLevels[type] == int.MaxValue;
    }

    private void MakeUpgrade(UpgradeType type)
    {
        long defaultCost = UpgradeCosts(type);
        int currentLevel = _UpgradeLevels[type];

        long finalCost = defaultCost * currentLevel;
        SpendCurrency(finalCost);

        _UpgradeLevels[type] ++;
    }

    public bool IsUpgradeAffoedable(UpgradeType type)
    {
        return _mainCurrency >= _Upgradescosts[type];
    }
    public long UpgradeCosts(UpgradeType type)
    {
        return _Upgradescosts[type];
    }
    private void SaveData()
    {
        // Do not replace an existing save if initialization has not completed.
        if (!_loaded) return;

        PlayerPrefs.SetString(IncomeBoostEndKey, _incomeBoost.EndUtcTicks.ToString());
        PlayerPrefs.SetString(DailyClaimDayKey, _dailyReward.LastClaimDayUtcTicks.ToString());
        PlayerPrefs.SetInt(DailyStreakKey, _dailyReward.Streak);
        PlayerPrefs.SetInt(EconomyVersionKey, EconomyBalance.Version);
        PlayerPrefs.SetString(CurrencyKey, _mainCurrency.ToString());
        PlayerPrefs.SetString(EarnedKey, _earned.ToString("0", Invariant));
        PlayerPrefs.SetString(CurrentIncomeKey, _currentIncome.ToString());
        PlayerPrefs.SetInt(PickaxeLvlKey, _UpgradeLevels[UpgradeType.Pickaxe]);
        PlayerPrefs.SetInt(FactoryLvlKey, _UpgradeLevels[UpgradeType.Factory]);
        PlayerPrefs.SetInt(LaboratoryLvlKey, _UpgradeLevels[UpgradeType.Laboratory]);
        PlayerPrefs.SetInt(RobotLvlKey, _UpgradeLevels[UpgradeType.Robot]);
        PlayerPrefs.SetInt(SpaceStationLvlKey, _UpgradeLevels[UpgradeType.SpaceStation]);
        PlayerPrefs.SetInt(QuantumCoreLvlKey, _UpgradeLevels[UpgradeType.QuantumCore]);
        PlayerPrefs.SetInt(GalaxyGeneratorLvlKey, _UpgradeLevels[UpgradeType.GalaxyGenerator]);
        PlayerPrefs.SetInt(BlackHoleLvlKey, _UpgradeLevels[UpgradeType.BlackHole]);
        PlayerPrefs.SetInt(CubeLvlKey, _UpgradeLevels[UpgradeType.Cube]);
        PlayerPrefs.SetInt(GloweLvlKey, _UpgradeLevels[UpgradeType.Glowe]);
        PlayerPrefs.SetInt(TotalClicksKey, _totalClicks);
        PlayerPrefs.SetFloat(TotalPlayTimeKey, _totalPlayTime);


        PlayerPrefs.SetInt(ClickPowerKey, _clickPower);
        PlayerPrefs.SetInt(CriticalChanceLevelKey, _criticalChanceLevel);
        PlayerPrefs.SetInt(CriticalMultiplierLevelKey, _criticalMultiplierLevel);
        PlayerPrefs.SetString(ClickPowerCostKey, _clickPowerCost.ToString());
        PlayerPrefs.SetInt(ClickPowerLevelKey, _clickPowerLevel);

        PlayerPrefs.SetString(
            PickaxeCostKey,
            _Upgradescosts[UpgradeType.Pickaxe].ToString()
        );

        PlayerPrefs.SetString(
            GloweCostKey,
            _Upgradescosts[UpgradeType.Glowe].ToString()
        );

        PlayerPrefs.SetString(
            CubeCostKey,
            _Upgradescosts[UpgradeType.Cube].ToString()
        );


        PlayerPrefs.SetString(
            LastSaveTimeKey,
            System.DateTime.Now.ToBinary().ToString()
        );

        
        PlayerPrefs.Save();
        _saveTimer = 0f;
        WriteSaveBackup();


    }

    private static bool ValidNumber(string value) =>
        long.TryParse(value, out long number) && number >= 0;

    private static bool ValidTime(string value)
    {
        if (!long.TryParse(value, out long binary)) return false;
        try
        {
            var date = System.DateTime.FromBinary(binary);
            return date.Year >= 2000 && date <= System.DateTime.Now.AddMinutes(5);
        }
        catch (System.ArgumentException) { return false; }
    }

    private static bool ValidInt(string key, int value)
    {
        if (value < 0) return false;
        if (key.EndsWith("Lvl") || key == ClickPowerLevelKey || key == ClickPowerKey)
            return value >= 1 && value <= 512;
        if (key == CriticalChanceLevelKey) return value <= ClickRules.MaxChanceLevel;
        if (key == CriticalMultiplierLevelKey) return value <= ClickRules.MaxMultiplierLevel;
        if (key == DailyStreakKey) return value <= DailyRewardState.CycleLength;
        if (key == "current_location") return value <= 4;
        if (key == StreakGoals.PaidKey) return value <= StreakGoals.Targets.Length;
        if (key == "PrestigePoints" || key == "RebirthCount") return value <= 1000000;
        if (key.EndsWith("_unlocked") || key == StreakGoals.UpdatedKey || key == "TutorialCompleted")
            return value <= 1;
        return true;
    }

    private static bool IsDerivedString(string key) =>
        key == CurrentIncomeKey || key == ClickPowerCostKey || key == PickaxeCostKey ||
        key == GloweCostKey || key == CubeCostKey;

    private static SaveBackup ReadBackup()
    {
        string path = Path.Combine(Application.persistentDataPath, "clicker-save.json");
        foreach (var name in new[] { path, path + ".bak" })
        {
            try
            {
                if (!File.Exists(name) || new FileInfo(name).Length > 65536) continue;
                var copy = JsonUtility.FromJson<SaveBackup>(File.ReadAllText(name));
                if (copy == null || (copy.version != 4 && copy.version != 5) ||
                    copy.values == null || copy.values.Length != BackupIntKeys.Length - (copy.version == 4 ? 9 : 0) ||
                    !ValidNumber(copy.currency) || !ValidTime(copy.lastSaveTime) ||
                    !ValidInt("PrestigePoints", copy.prestigePoints) || !ValidInt("RebirthCount", copy.rebirthCount))
                    continue;
                bool valid = true;
                for (int i = 0; i < copy.values.Length; i++)
                {
                    string key = BackupIntKeys[i];
                    if (IsDerivedString(key)) continue;
                    if (!ValidInt(key, copy.values[i])) valid = false;
                }
                if (valid) return copy;
            }
            catch (System.Exception ex) { Debug.LogWarning("Unreadable save backup: " + ex.Message); }
        }
        return null;
    }

    private static void RepairSave()
    {
        // An empty profile is a fresh start. Do not resurrect a deliberately cleared profile.
        if (!PlayerPrefs.HasKey(CurrencyKey) && !PlayerPrefs.HasKey(LastSaveTimeKey) &&
            !PlayerPrefs.HasKey(EconomyVersionKey)) return;
        SaveBackup copy = null;
        bool checkedBackup = false;
        SaveBackup Backup()
        {
            if (!checkedBackup) { copy = ReadBackup(); checkedBackup = true; }
            return copy;
        }

        string rawCurrency = PlayerPrefs.GetString(CurrencyKey, "");
        bool legacy = rawCurrency.Length == 0 && PlayerPrefs.GetInt(CurrencyKey, -1) >= 0;
        if (!legacy && !ValidNumber(rawCurrency))
            PlayerPrefs.SetString(CurrencyKey, Backup()?.currency ?? "0");
        if (!ValidTime(PlayerPrefs.GetString(LastSaveTimeKey, "")))
            PlayerPrefs.SetString(LastSaveTimeKey, Backup()?.lastSaveTime ?? System.DateTime.Now.ToBinary().ToString());
        if (!decimal.TryParse(PlayerPrefs.GetString(EarnedKey, ""), System.Globalization.NumberStyles.Integer,
            Invariant, out decimal earned) || earned < 0)
            PlayerPrefs.SetString(EarnedKey, Backup()?.lifetimeEarned ?? "0");

        for (int i = 0; i < BackupIntKeys.Length; i++)
        {
            string key = BackupIntKeys[i];
            // Income and costs are strings recalculated from levels, not int preferences.
            if (IsDerivedString(key)) continue;
            if (ValidInt(key, PlayerPrefs.GetInt(key, -1))) continue;
            if (!PlayerPrefs.HasKey(key) && (key.StartsWith("click_") && key.EndsWith("_unlocked") || key == "first_steps_unlocked")) continue;
            var backup = Backup();
            int fallback = ValidInt(key, 0) ? 0 : 1;
            PlayerPrefs.SetInt(key, backup != null && i < backup.values.Length ? backup.values[i] : fallback);
        }
        if (!ValidInt("PrestigePoints", PlayerPrefs.GetInt("PrestigePoints", -1)))
            PlayerPrefs.SetInt("PrestigePoints", Backup()?.prestigePoints ?? 0);
        if (!ValidInt("RebirthCount", PlayerPrefs.GetInt("RebirthCount", -1)))
            PlayerPrefs.SetInt("RebirthCount", Backup()?.rebirthCount ?? 0);
        long now = System.DateTime.UtcNow.Ticks;
        void RepairTicks(string key, long limit)
        {
            if (long.TryParse(PlayerPrefs.GetString(key, ""), out long ticks) && ticks >= 0 && ticks <= limit) return;
            string saved = key == IncomeBoostEndKey ? Backup()?.incomeBoostEndUtcTicks : Backup()?.dailyClaimDayUtcTicks;
            PlayerPrefs.SetString(key, long.TryParse(saved, out ticks) && ticks >= 0 && ticks <= limit ? saved : "0");
        }
        RepairTicks(IncomeBoostEndKey, now + IncomeBoostState.DurationSeconds * System.TimeSpan.TicksPerSecond);
        RepairTicks(DailyClaimDayKey, now);
    }

    private void LoadData()
    {
        // Older versions stored currency as an int. Keep that progress on upgrade.
        long.TryParse(PlayerPrefs.GetString(IncomeBoostEndKey, "0"), out long boostEnd);
        _incomeBoost = new IncomeBoostState(boostEnd);
        long.TryParse(PlayerPrefs.GetString(DailyClaimDayKey, "0"), out long dailyClaimDay);
        _dailyReward = new DailyRewardState(dailyClaimDay, PlayerPrefs.GetInt(DailyStreakKey, 0));
        string savedCurrency = PlayerPrefs.GetString(CurrencyKey, "");
        if (!long.TryParse(savedCurrency, out _mainCurrency))
        {
            _mainCurrency = System.Math.Max(0, PlayerPrefs.GetInt(CurrencyKey, 0));
        }
        string savedIncome = PlayerPrefs.GetString(CurrentIncomeKey, "1");

        _UpgradeLevels[UpgradeType.Pickaxe] = PlayerPrefs.GetInt(PickaxeLvlKey, 1);
		_UpgradeLevels[UpgradeType.Glowe] = PlayerPrefs.GetInt(GloweLvlKey, 1);
		_UpgradeLevels[UpgradeType.Cube] = PlayerPrefs.GetInt(CubeLvlKey, 1);
        _UpgradeLevels[UpgradeType.Factory] = PlayerPrefs.GetInt(FactoryLvlKey, 1);
        _UpgradeLevels[UpgradeType.Laboratory] = PlayerPrefs.GetInt(LaboratoryLvlKey, 1);
        _UpgradeLevels[UpgradeType.Robot] = PlayerPrefs.GetInt(RobotLvlKey, 1);
        _UpgradeLevels[UpgradeType.SpaceStation] = PlayerPrefs.GetInt(SpaceStationLvlKey, 1);
        _UpgradeLevels[UpgradeType.QuantumCore] = PlayerPrefs.GetInt(QuantumCoreLvlKey, 1);
        _UpgradeLevels[UpgradeType.GalaxyGenerator] = PlayerPrefs.GetInt(GalaxyGeneratorLvlKey, 1);
        _UpgradeLevels[UpgradeType.BlackHole] = PlayerPrefs.GetInt(BlackHoleLvlKey, 1);

        _currentIncome = EconomyBalance.IncomeForLevels(
    _UpgradeLevels[UpgradeType.Pickaxe],
    _UpgradeLevels[UpgradeType.Glowe],
    _UpgradeLevels[UpgradeType.Cube],
    _UpgradeLevels[UpgradeType.Factory],
    _UpgradeLevels[UpgradeType.Laboratory],
    _UpgradeLevels[UpgradeType.Robot],
    _UpgradeLevels[UpgradeType.SpaceStation],
    _UpgradeLevels[UpgradeType.QuantumCore],
    _UpgradeLevels[UpgradeType.GalaxyGenerator],
    _UpgradeLevels[UpgradeType.BlackHole]
);
        // Preserve earned income from saves made with earlier upgrade values.
        if (long.TryParse(savedIncome, out long previousIncome) && previousIncome <= long.MaxValue / 10000)
            _currentIncome = System.Math.Max(_currentIncome, previousIncome);



        _totalClicks = PlayerPrefs.GetInt(TotalClicksKey, 0);
        Debug.Log("LOADED TOTAL CLICKS: " + _totalClicks);
        _totalPlayTime = PlayerPrefs.GetFloat(TotalPlayTimeKey, 0f);

        _clickPower = System.Math.Max(1, PlayerPrefs.GetInt(ClickPowerKey, _clickPower));
        _clickPowerLevel = System.Math.Max(1, PlayerPrefs.GetInt(ClickPowerLevelKey, 1));
        // Remove the old starting bonus while keeping each purchased +1.
        if (PlayerPrefs.GetInt("RebirthCount", 0) > 0 &&
            (long)_clickPower - _clickPowerLevel == 99)
        {
            _clickPower = _clickPowerLevel;
        }
        _criticalChanceLevel = Mathf.Clamp(PlayerPrefs.GetInt(CriticalChanceLevelKey, 0), 0, ClickRules.MaxChanceLevel);
        _criticalMultiplierLevel = Mathf.Clamp(PlayerPrefs.GetInt(CriticalMultiplierLevelKey, 0), 0, ClickRules.MaxMultiplierLevel);

        _clickPowerCost =
            EconomyBalance.ClickPowerCost(_clickPowerLevel);

        _Upgradescosts[UpgradeType.Pickaxe] =
    EconomyBalance.UpgradeCost(
        UpgradeType.Pickaxe,
        _UpgradeLevels[UpgradeType.Pickaxe]
    );

        _Upgradescosts[UpgradeType.Glowe] =
            EconomyBalance.UpgradeCost(
                UpgradeType.Glowe,
                _UpgradeLevels[UpgradeType.Glowe]
            );

        _Upgradescosts[UpgradeType.Cube] =
            EconomyBalance.UpgradeCost(
                UpgradeType.Cube,
                _UpgradeLevels[UpgradeType.Cube]
            );
        _Upgradescosts[UpgradeType.Factory] =
    EconomyBalance.UpgradeCost(
        UpgradeType.Factory,
        _UpgradeLevels[UpgradeType.Factory]
    );

        _Upgradescosts[UpgradeType.Laboratory] =
            EconomyBalance.UpgradeCost(
                UpgradeType.Laboratory,
                _UpgradeLevels[UpgradeType.Laboratory]
            );

        _Upgradescosts[UpgradeType.Robot] =
            EconomyBalance.UpgradeCost(
                UpgradeType.Robot,
                _UpgradeLevels[UpgradeType.Robot]
            );

        _Upgradescosts[UpgradeType.SpaceStation] =
            EconomyBalance.UpgradeCost(
                UpgradeType.SpaceStation,
                _UpgradeLevels[UpgradeType.SpaceStation]
            );

        _Upgradescosts[UpgradeType.QuantumCore] =
            EconomyBalance.UpgradeCost(
                UpgradeType.QuantumCore,
                _UpgradeLevels[UpgradeType.QuantumCore]
            );

        _Upgradescosts[UpgradeType.GalaxyGenerator] =
            EconomyBalance.UpgradeCost(
                UpgradeType.GalaxyGenerator,
                _UpgradeLevels[UpgradeType.GalaxyGenerator]
            );

        _Upgradescosts[UpgradeType.BlackHole] =
            EconomyBalance.UpgradeCost(
                UpgradeType.BlackHole,
                _UpgradeLevels[UpgradeType.BlackHole]
            );  

        // Keep currency, click power and levels; migrate prices and grant any improved income.
        if (PlayerPrefs.GetInt(EconomyVersionKey, 0) < EconomyBalance.Version)
        {
            foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
            {
                _UpgradeLevels[type] = System.Math.Max(1, _UpgradeLevels[type]);
                _Upgradescosts[type] = EconomyBalance.UpgradeCost(type, _UpgradeLevels[type]);
            }
            _clickPowerLevel = System.Math.Max(1, _clickPowerLevel);
            _clickPowerCost = EconomyBalance.ClickPowerCost(_clickPowerLevel);
            _currentIncome = System.Math.Max(
                _currentIncome,
                EconomyBalance.IncomeForLevels(
                    _UpgradeLevels[UpgradeType.Pickaxe],
                    _UpgradeLevels[UpgradeType.Glowe],
                    _UpgradeLevels[UpgradeType.Cube],
                    _UpgradeLevels[UpgradeType.Factory],
                    _UpgradeLevels[UpgradeType.Laboratory],
                    _UpgradeLevels[UpgradeType.Robot],
                    _UpgradeLevels[UpgradeType.SpaceStation],
                    _UpgradeLevels[UpgradeType.QuantumCore],
                    _UpgradeLevels[UpgradeType.GalaxyGenerator],
                    _UpgradeLevels[UpgradeType.BlackHole]
                )
            );
        }

        Debug.Log("Game Loaded!");

    }

    private void WriteSaveBackup()
    {
        string path = Path.Combine(Application.persistentDataPath, "clicker-save.json");
        string temporaryPath = path + ".tmp";
        try
        {
            var backup = new SaveBackup
            {
                prestigePoints = PlayerPrefs.GetInt("PrestigePoints", 0),
                rebirthCount = PlayerPrefs.GetInt("RebirthCount", 0),
                incomeBoostEndUtcTicks = _incomeBoost.EndUtcTicks.ToString(),
                dailyClaimDayUtcTicks = _dailyReward.LastClaimDayUtcTicks.ToString(),
                currency = _mainCurrency.ToString(),
                lifetimeEarned = _earned.ToString("0", Invariant),
                highestBalance = HighestBalance.ToString(Invariant),
                lastSaveTime = PlayerPrefs.GetString(LastSaveTimeKey, ""),
                values = new int[BackupIntKeys.Length]
            };
            for (int i = 0; i < BackupIntKeys.Length; i++)
            {
                string key = BackupIntKeys[i];
                if (IsDerivedString(key)) continue;
                backup.values[i] = PlayerPrefs.GetInt(key, 0);
            }

            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(backup, true));
            if (File.Exists(path))
            {
                File.Replace(temporaryPath, path, path + ".bak");
            }
            else
            {
                File.Move(temporaryPath, path);
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("Could not write save backup: " + exception.Message);
        }
    }

    public bool CanBuyUpgrade(UpgradeType type)
    {
         long cost = _Upgradescosts[type];

        return !IsUpgradeMaxed(type) && _mainCurrency >= cost;
    }

    public long GetUpgradeCosts(UpgradeType type)
    {
        return _Upgradescosts[type];
    }

    public long GetUpgradeCostForAmount(UpgradeType type, int amount)
    {
        long totalCost = 0;

        int currentLevel = _UpgradeLevels[type];

        for (int i = 0; i < amount; i++)
        {
            long cost = EconomyBalance.UpgradeCost(type, currentLevel + i);

            if (totalCost > long.MaxValue - cost)
                return long.MaxValue;

            totalCost += cost;
        }

        return totalCost;
    }

    private void CalculateOfflineIncome()
    {
        if (!PlayerPrefs.HasKey(LastSaveTimeKey))
        {

            return;
        }

        string savedTime = PlayerPrefs.GetString(LastSaveTimeKey);

        if (!long.TryParse(savedTime, out long binaryTime)) return;
        System.DateTime lastTime;
        try
        {
            lastTime = System.DateTime.FromBinary(binaryTime);
        }
        catch (System.ArgumentException)
        {
            return;
        }

        System.TimeSpan timeAway =
            System.DateTime.Now - lastTime;

        double secondsAway = System.Math.Max(0, timeAway.TotalSeconds);

        double maxOfflineSeconds = 8 * 60 * 60;
        secondsAway = System.Math.Min(secondsAway, maxOfflineSeconds);

        if (_timeToDo <= 0f) return;

        long boostedTicks = _incomeBoost.BonusTicks(lastTime.ToUniversalTime(), System.DateTime.UtcNow, _timeToDo);
        double earned = (System.Math.Floor(secondsAway / _timeToDo) + boostedTicks) * BaseIncome;
        long offlineIncome = earned >= long.MaxValue ? long.MaxValue : (long)earned;
        CreditCurrency(offlineIncome);

        Debug.Log(
            "Offline for " +
            Mathf.FloorToInt((float)secondsAway) +
            " seconds. Earned: " +
            offlineIncome
        );
    }

    public void RegisterClick()
    {
        if (_totalClicks < int.MaxValue)
            _totalClicks++;

        AchievementManager.Instance?.CheckAchievements(_totalClicks);
    }

    public void RequestUpgrade(UpgradeType type)
    {
        if (IsUpgradeMaxed(type))
            return;

        long costs = _Upgradescosts[type];

        if (_mainCurrency < costs)
        {
            Debug.Log("Not enough currency to upgrade");
            MessageUI.Instance?.ShownotEnoughMoney();
            return;
        }

        long gain = EconomyBalance.UpgradeGain(type, _UpgradeLevels[type]);

        _currentIncome = System.Math.Min(_currentIncome, long.MaxValue - gain) + gain;

        _UpgradeLevels[type]++;

        _Upgradescosts[type] =
            EconomyBalance.UpgradeCost(type, _UpgradeLevels[type]);

        SpendCurrency(costs);

        AudioManager.Instance?.PlayUpgrade();

        SaveData();
    }

    public void RequestUpgradeAmount(UpgradeType type, int amount)
    {
        long totalCost = GetUpgradeCostForAmount(type, amount);

        if (_mainCurrency < totalCost)
        {
            MessageUI.Instance?.ShownotEnoughMoney();
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            RequestUpgrade(type);
        }
    }


    public void SetBuyModeX1()
    {
        CurrentBuyMode = BuyMode.X1;
    }

    public void SetBuyModeX10()
    {
        CurrentBuyMode = BuyMode.X10;
    }

    public void SetBuyModeMax()
    {
        CurrentBuyMode = BuyMode.Max;
    }

    public void BuyPickaxeX1()
    {
        RequestUpgradeAmount(UpgradeType.Pickaxe, 1);
    }

    public void BuyPickaxeX10()
    {
        RequestUpgradeAmount(UpgradeType.Pickaxe, 10);
    }

    public void BuyGloweX1()
    {
        RequestUpgradeAmount(UpgradeType.Glowe, 1);
    }

    public void BuyGloweX10()
    {
        RequestUpgradeAmount(UpgradeType.Glowe, 10);
    }

    public void BuyCubeX1()
    {
        RequestUpgradeAmount(UpgradeType.Cube, 1);
    }

    public void BuyCubeX10()
    {
        RequestUpgradeAmount(UpgradeType.Cube, 10);
    }

    public void BuyClickPowerX1()
    {
        UpgradeClickPower();
    }

    public void BuyClickPowerX10()
    {
        for (int i = 0; i < 10; i++)
        {
            if (IsClickPowerMaxed || _mainCurrency < _clickPowerCost)
                break;

            UpgradeClickPower();
        }
    }

    public void RequestMultipleUpgrades(UpgradeType type)
    {
        int count = CurrentBuyMode == BuyMode.X1 ? 1 :
                    CurrentBuyMode == BuyMode.X10 ? 10 : int.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (!CanBuyUpgrade(type))
                break;

            RequestUpgrade(type);
        }
    }

    public void RequestUpgradeMax(UpgradeType type)
    {
        while (CanBuyUpgrade(type))
        {
            RequestUpgrade(type);
        }
    }

    public void BuyPickaxeMax()
    {
        RequestUpgradeMax(UpgradeType.Pickaxe);
    }

    public void BuyGloweMax()
    {
        RequestUpgradeMax(UpgradeType.Glowe);
    }

    public void BuyCubeMax()
    {
        RequestUpgradeMax(UpgradeType.Cube);
    }

    public void ResetForRebirth()
    {
        LocationManager.ResetForRebirth();
        _clickPower = InitialClickPower;
        _clickPowerLevel = 1;
        _clickPowerCost = EconomyBalance.ClickPowerCost(_clickPowerLevel);

        _timer = 0f;
        _incomeBoost = new IncomeBoostState();
        _mainCurrency = 0;
        _currentIncome = 1;

        foreach (UpgradeType type in _UpgradeLevels.Keys.ToList())
        {
            _UpgradeLevels[type] = 1;
            _Upgradescosts[type] = EconomyBalance.UpgradeCost(type, 1);
        }

        SaveData();
    }
}
