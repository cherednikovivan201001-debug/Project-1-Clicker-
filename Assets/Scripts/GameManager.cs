using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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


    private int _mainCurrency = 0;

    private int _clickPower = 1;
    public int ClickPower => _clickPower;

    public int MainCurrency => _mainCurrency;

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

        //PlayerPrefs.DeleteAll();

        LoadData();

        CalculateOfflineIncome();
    }

    private void Update()
    {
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
        PlayerPrefs.SetInt(CurrencyKey, _mainCurrency);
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

        Debug.Log("Game Saved");
    }

    private void LoadData()
    {
        _mainCurrency = PlayerPrefs.GetInt(CurrencyKey, 0);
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

        long binaryTime = long.Parse(savedTime);

        System.DateTime lastTime =
            System.DateTime.FromBinary(binaryTime);

        System.TimeSpan timeAway =
            System.DateTime.Now - lastTime;

        double secondsAway = timeAway.TotalSeconds;

        int incomeTicks = Mathf.FloorToInt(
            (float)(secondsAway / _timeToDo)
        );

        int offlineIncome = incomeTicks * _currentIncome;

        _mainCurrency += offlineIncome;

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