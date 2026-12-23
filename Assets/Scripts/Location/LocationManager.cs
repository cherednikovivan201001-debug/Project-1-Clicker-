using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LocationManager : MonoBehaviour
{
    private void Awake()
    {
        Instance = this;

        LoadLocations();

        if (_locationBackground != null)
        {
            UpdateBackground();
        }
    }

    public static LocationManager Instance { get; private set; }

    [SerializeField] private Image _locationBackground;

    [SerializeField] private float _backgroundFadeDuration = 0.4f;

    [SerializeField] private Sprite _forestBackground;
    [SerializeField] private Sprite _desertBackground;
    [SerializeField] private Sprite _iceWorldBackground;
    [SerializeField] private Sprite _volcanoBackground;
    [SerializeField] private Sprite _spaceBackground;

    private LocationType _currentLocation = LocationType.Forest;

    public LocationType CurrentLocation => _currentLocation;

    private bool _desertUnlocked = false;
    private bool _iceWorldUnlocked = false;
    private bool _volcanoUnlocked = false;
    private bool _spaceUnlocked = false;

    private const string DesertUnlockedKey = "desert_unlocked";
    private const string IceWorldUnlockedKey = "ice_world_unlocked";
    private const string VolcanoUnlockedKey = "volcano_unlocked";
    private const string SpaceUnlockedKey = "space_unlocked";
    private const string CurrentLocationKey = "current_location";
    public long GetLocationCost(LocationType location)
    {
        switch (location)
        {
            case LocationType.Forest:
                return 0L;

            case LocationType.Desert:
                return 250_000_000L;

            case LocationType.IceWorld:
                return 4_000_000_000L;

            case LocationType.Volcano:
                return 64_000_000_000L;

            case LocationType.Space:
                return 1_000_000_000_000L;

            default:
                return 0L;
        }
    }

    public bool IsLocationUnlocked(LocationType location)
    {
        switch (location)
        {
            case LocationType.Forest:
                return true;

            case LocationType.Desert:
                return _desertUnlocked;

            case LocationType.IceWorld:
                return _iceWorldUnlocked;

            case LocationType.Volcano:
                return _volcanoUnlocked;

            case LocationType.Space:
                return _spaceUnlocked;

            default:
                return false;
        }
    }
    public bool UnlockLocation(LocationType location)
    {
        if (IsLocationUnlocked(location))
            return false;

        long cost = GetLocationCost(location);

        if (GameManager.Instance.MainCurrency < cost)
            return false;

        if (cost <= 0) return false;

        switch (location)
        {
            case LocationType.Desert:
                _desertUnlocked = true;
                break;

            case LocationType.IceWorld:
                _iceWorldUnlocked = true;
                break;

            case LocationType.Volcano:
                _volcanoUnlocked = true;
                break;

            case LocationType.Space:
                _spaceUnlocked = true;
                break;
        }

        SaveLocations();
        GameManager.Instance.PayForLocation(cost);

        return true;
    }
    private void SaveLocations()
    {
        PlayerPrefs.SetInt(DesertUnlockedKey, _desertUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(IceWorldUnlockedKey, _iceWorldUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(VolcanoUnlockedKey, _volcanoUnlocked ? 1 : 0);
        PlayerPrefs.SetInt(SpaceUnlockedKey, _spaceUnlocked ? 1 : 0);
    }

    public static void ResetForRebirth()
    {
        // GameManager saves all rebirth changes together.
        PlayerPrefs.SetInt(DesertUnlockedKey, 0);
        PlayerPrefs.SetInt(IceWorldUnlockedKey, 0);
        PlayerPrefs.SetInt(VolcanoUnlockedKey, 0);
        PlayerPrefs.SetInt(SpaceUnlockedKey, 0);
        PlayerPrefs.SetInt(CurrentLocationKey, (int)LocationType.Forest);

        var manager = Instance;
        if (!manager) return;
        manager.LoadLocations();
        if (!manager._locationBackground) return;
        manager.StopAllCoroutines();
        manager.UpdateBackground();
        var color = manager._locationBackground.color;
        color.a = 1f;
        manager._locationBackground.color = color;
    }

    private void LoadLocations()
    {
        _desertUnlocked = PlayerPrefs.GetInt(DesertUnlockedKey, 0) == 1;
        _iceWorldUnlocked = PlayerPrefs.GetInt(IceWorldUnlockedKey, 0) == 1;
        _volcanoUnlocked = PlayerPrefs.GetInt(VolcanoUnlockedKey, 0) == 1;
        _spaceUnlocked = PlayerPrefs.GetInt(SpaceUnlockedKey, 0) == 1;
        _currentLocation = (LocationType)PlayerPrefs.GetInt(CurrentLocationKey, 0);

        if (!IsLocationUnlocked(_currentLocation))
            _currentLocation = LocationType.Forest;
    }

    public bool SelectLocation(LocationType location)
    {
        if (!IsLocationUnlocked(location))
            return false;

        _currentLocation = location;

        if (_locationBackground != null)
        {
            StopAllCoroutines();
            StartCoroutine(ChangeBackgroundSmoothly());
        }

        PlayerPrefs.SetInt(CurrentLocationKey, (int)_currentLocation);
        PlayerPrefs.Save();

        return true;
    }

    public double GetLocationMultiplier() => MultiplierFor(_currentLocation);

    public static double MultiplierFor(LocationType location)
    {
        switch (location)
        {
            case LocationType.Forest:
                return 1.0;

            case LocationType.Desert:
                return 1.5;

            case LocationType.IceWorld:
                return 2.25;

            case LocationType.Volcano:
                return 3.4;

            case LocationType.Space:
                return 5.1;

            default:
                return 1.0;
        }
    }

    private void UpdateBackground()
    {
        if (_locationBackground == null)
        {
            Debug.LogWarning("Location Background is not assigned!");
            return;
        }

        switch (_currentLocation)
        {
            case LocationType.Forest:
                _locationBackground.sprite = _forestBackground;
                break;

            case LocationType.Desert:
                _locationBackground.sprite = _desertBackground;
                break;

            case LocationType.IceWorld:
                _locationBackground.sprite = _iceWorldBackground;
                break;

            case LocationType.Volcano:
                _locationBackground.sprite = _volcanoBackground;
                break;

            case LocationType.Space:
                _locationBackground.sprite = _spaceBackground;
                break;
        }
    }

    private IEnumerator ChangeBackgroundSmoothly()
    {
        float time = 0f; float startAlpha = _locationBackground.color.a;

        while (time < _backgroundFadeDuration)
        {
            time += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(startAlpha, 0f, time / _backgroundFadeDuration);

            Color color = _locationBackground.color;
            color.a = alpha;
            _locationBackground.color = color;

            yield return null;
        }

        UpdateBackground();

        time = 0f;

        while (time < _backgroundFadeDuration)
        {
            time += Time.unscaledDeltaTime;

            float alpha = time / _backgroundFadeDuration;

            Color color = _locationBackground.color;
            color.a = alpha;
            _locationBackground.color = color;

            yield return null;
        }

        Color finalColor = _locationBackground.color;
        finalColor.a = 1f;
        _locationBackground.color = finalColor;
    }
}