using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    //private int GetUpgradeLevel = 1;

    public Dictionary<UpgradeType, int> _Upgradescosts = new Dictionary<UpgradeType, int>()
    {
        {UpgradeType.Pickaxe, 25 },
        {UpgradeType.Glowe, 50 },
        {UpgradeType.Cube, 100 }
    };

    public Dictionary<UpgradeType, int> _UpgradeLevels = new Dictionary<UpgradeType, int>()
    {
       {UpgradeType.Pickaxe, 1},
       {UpgradeType.Glowe, 1},
       {UpgradeType.Cube, 1},
    };


    private long _mainCurrency = 0;

    private int _clickPower = 1;
    public int ClickPower => _clickPower;

    public long MainCurrency => _mainCurrency;

    private int _currentIncome = 1;

    private int _totalClicks = 0;

    private int _clickPowerCost = 100;

    public int ClickPowerCost => _clickPowerCost;

    public int TotalClicks => _totalClicks;

    public int CurrentIncome => _currentIncome;

    public const string PickaxeLvlKey = "PickaxeLvl";

    public const string GloweLvlKey = "GloweLvl";

    public const string CubeLvlKey = "CubeLvl";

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
        "click_overlord_unlocked"
    };

    [System.Serializable]
    private class SaveBackup
    {
        public int version = 1;
        public string currency;
        public string lastSaveTime;
        public int[] values;
    }

    [SerializeField] private float _timeToDo = 2f;

    [SerializeField] public UpgradeType _upgradeManager;


    private int _clickPowerLevel = 1;
    public int ClickPowerLevel => _clickPowerLevel;

    public void UpgradeClickPower()
    {
        if (_mainCurrency < _clickPowerCost)
        {
            MessageUI.Instance.ShownotEnoughMoney();
            return;
        }

        _mainCurrency -= _clickPowerCost;

        _clickPower++;

        _clickPowerLevel++;

        _clickPowerCost = Mathf.RoundToInt(_clickPowerCost * 1.5f);

        SaveData();
    }

    public int GetUpgradeLevel(UpgradeType type)
    {
        return _UpgradeLevels[type];
    }

    private void Awake()
    {
        Debug.Log("Program awaked");

        Instance = this;

        LoadData();

        CalculateOfflineIncome();
        _loaded = true;
    }

    private void Update()
    {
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
        _mainCurrency += _currentIncome;

        Debug.Log(_mainCurrency);
    }

    public void AddCurrency(int amount)
    {
        _mainCurrency += amount;
    }
    public void SpendCurrency(int currency)
    {
        _mainCurrency -= currency;
    }

    public void RequestUpgrade(UpgradeType type)
    {
        int costs = _Upgradescosts[type];



        if (_mainCurrency < costs)
        {
            Debug.Log("Not enough currency to upgrade");
            MessageUI.Instance.ShownotEnoughMoney();
            return;
        }

        switch (type)
        {
            case UpgradeType.Pickaxe:
                _currentIncome += 5;
                break;
            case UpgradeType.Glowe:
                _currentIncome += 8;
                break;
            case UpgradeType.Cube:
                _currentIncome += 80;
                break;            
        }

        _UpgradeLevels[type]++;

        _Upgradescosts[type] = Mathf.RoundToInt(costs * 1.5f);

        SpendCurrency(costs);

        AudioManager.Instance.PlayUpgrade();
        
        SaveData();

    }

    private void MakeUpgrade(UpgradeType type)
    {
        int defaultCost = UpgradeCosts(type);
        int currentLevel = _UpgradeLevels[type];

        int finalCost = defaultCost * currentLevel;
        SpendCurrency(finalCost);

        _UpgradeLevels[type] ++;
    }

    public bool IsUpgradeAffoedable(UpgradeType type)
    {
        return _mainCurrency >= _Upgradescosts[type];
    }
    public int UpgradeCosts (UpgradeType type)
    {   
        return  _Upgradescosts[type];
    }
    private void SaveData()
    {
        // Do not replace an existing save if initialization has not completed.
        if (!_loaded) return;

        PlayerPrefs.SetString(CurrencyKey, _mainCurrency.ToString());
        PlayerPrefs.SetInt(CurrentIncomeKey, _currentIncome);
        PlayerPrefs.SetInt(PickaxeLvlKey, _UpgradeLevels[UpgradeType.Pickaxe]);
        PlayerPrefs.SetInt(CubeLvlKey, _UpgradeLevels[UpgradeType.Cube]);
        PlayerPrefs.SetInt(GloweLvlKey, _UpgradeLevels[UpgradeType.Glowe]);
        PlayerPrefs.SetInt(TotalClicksKey, _totalClicks);


        PlayerPrefs.SetInt(ClickPowerKey, _clickPower);
        PlayerPrefs.SetInt(ClickPowerCostKey, _clickPowerCost);
        PlayerPrefs.SetInt(ClickPowerLevelKey, _clickPowerLevel);

        PlayerPrefs.SetInt(PickaxeCostKey, _Upgradescosts[UpgradeType.Pickaxe]);
        PlayerPrefs.SetInt(GloweCostKey, _Upgradescosts[UpgradeType.Glowe]);
        PlayerPrefs.SetInt(CubeCostKey, _Upgradescosts[UpgradeType.Cube]);
        

        PlayerPrefs.SetString(
            LastSaveTimeKey,
            System.DateTime.Now.ToBinary().ToString()
        );

        
        PlayerPrefs.Save();
        _saveTimer = 0f;
        WriteSaveBackup();

        Debug.Log("Game Saved");
    }

    private void LoadData()
    {
        // Older versions stored currency as an int. Keep that progress on upgrade.
        string savedCurrency = PlayerPrefs.GetString(CurrencyKey, "");
        if (!long.TryParse(savedCurrency, out _mainCurrency))
        {
            _mainCurrency = PlayerPrefs.GetInt(CurrencyKey, 0);
        }
        _currentIncome = PlayerPrefs.GetInt(CurrentIncomeKey, 1);


        _UpgradeLevels[UpgradeType.Pickaxe] = PlayerPrefs.GetInt(PickaxeLvlKey, 1);
		_UpgradeLevels[UpgradeType.Glowe] = PlayerPrefs.GetInt(GloweLvlKey, 1);
		_UpgradeLevels[UpgradeType.Cube] = PlayerPrefs.GetInt(CubeLvlKey, 1);
        _totalClicks = PlayerPrefs.GetInt(TotalClicksKey, 0);

        _clickPower = PlayerPrefs.GetInt(ClickPowerKey, 1);
        _clickPowerCost = PlayerPrefs.GetInt(ClickPowerCostKey, 100);
        _clickPowerLevel = PlayerPrefs.GetInt(ClickPowerLevelKey, _clickPower);

        _Upgradescosts[UpgradeType.Pickaxe] =
        PlayerPrefs.GetInt(PickaxeCostKey, 25);

        _Upgradescosts[UpgradeType.Glowe] =
            PlayerPrefs.GetInt(GloweCostKey, 50);

        _Upgradescosts[UpgradeType.Cube] =
            PlayerPrefs.GetInt(CubeCostKey, 100);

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
                currency = _mainCurrency.ToString(),
                lastSaveTime = PlayerPrefs.GetString(LastSaveTimeKey, ""),
                values = new int[BackupIntKeys.Length]
            };
            for (int i = 0; i < BackupIntKeys.Length; i++)
            {
                backup.values[i] = PlayerPrefs.GetInt(BackupIntKeys[i], 0);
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
        int cost = _Upgradescosts[type];

        return _mainCurrency >= cost;
    }

    public int GetUpgradeCosts(UpgradeType type)
    {
        return _Upgradescosts[type];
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
        if (_timeToDo <= 0f) return;

        double earned = System.Math.Floor(secondsAway / _timeToDo) * _currentIncome;
        long offlineIncome = earned >= long.MaxValue ? long.MaxValue : (long)earned;
        _mainCurrency = _mainCurrency > long.MaxValue - offlineIncome
            ? long.MaxValue : _mainCurrency + offlineIncome;

        Debug.Log(
            "Offline for " +
            Mathf.FloorToInt((float)secondsAway) +
            " seconds. Earned: " +
            offlineIncome
        );
    }

    public void RegisterClick()
    {
        _totalClicks++;

        Debug.Log("Total Clicks: " + _totalClicks);

        AchievementManager.Instance.CheckAchievements(_totalClicks);
    }
}
