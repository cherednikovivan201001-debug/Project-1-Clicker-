using TMPro;
using UnityEngine;

public class LocationsUI : MonoBehaviour
{
    [SerializeField] private GameObject _locationsPanel;

    [SerializeField] private TMP_Text _forestButtonText;

    [SerializeField] private TMP_Text _desertButtonText;

    [SerializeField] private TMP_Text _iceWorldButtonText;

    [SerializeField] private TMP_Text _volcanoButtonText;

    [SerializeField] private TMP_Text _spaceButtonText;

    private long _lastBalance = -1;
    private float _nextRefresh;
    private LocationType? _showMissing;

    public void OpenPanel()
    {
        _showMissing = null;
        _locationsPanel.SetActive(true);
        Refresh();
    }

    public void ClosePanel() => _locationsPanel.SetActive(false);
    public void SelectForest() => Choose(LocationType.Forest);
    public void BuyDesert() => Choose(LocationType.Desert);
    public void BuyIceWorld() => Choose(LocationType.IceWorld);
    public void BuyVolcano() => Choose(LocationType.Volcano);
    public void BuySpace() => Choose(LocationType.Space);

    private void Update()
    {
        if (!_forestButtonText || !_locationsPanel || !_locationsPanel.activeInHierarchy ||
            !GameManager.Instance || Time.unscaledTime < _nextRefresh) return;
        _nextRefresh = Time.unscaledTime + 0.2f;
        if (_lastBalance != GameManager.Instance.MainCurrency) Refresh();
    }

    private void Choose(LocationType location)
    {
        var manager = LocationManager.Instance;
        if (!manager || !GameManager.Instance) return;
        _showMissing = null;
        if (!manager.IsLocationUnlocked(location) && !manager.UnlockLocation(location))
            _showMissing = location;
        else if (manager.CurrentLocation != location)
            manager.SelectLocation(location);
        Refresh();
    }

    private void Refresh()
    {
        if (!LocationManager.Instance || !GameManager.Instance) return;
        _lastBalance = GameManager.Instance.MainCurrency;
        Show(LocationType.Forest, _forestButtonText);
        Show(LocationType.Desert, _desertButtonText);
        Show(LocationType.IceWorld, _iceWorldButtonText);
        Show(LocationType.Volcano, _volcanoButtonText);
        Show(LocationType.Space, _spaceButtonText);
    }

    private void Show(LocationType location, TMP_Text label)
    {
        if (!label) return;
        var manager = LocationManager.Instance;
        long cost = manager.GetLocationCost(location);
        bool selected = manager.CurrentLocation == location;
        bool owned = manager.IsLocationUnlocked(location);
        bool ready = _lastBalance >= cost;
        label.enableAutoSizing = true;
        label.fontSizeMin = 14;
        label.text = selected ? "SELECTED" : owned ? "SELECT" :
            _showMissing == location && !ready ? "NEED +" + NumberFormatter.FormatNumber(cost - _lastBalance) :
            "BUY " + NumberFormatter.FormatNumber(cost);
        label.color = selected ? new Color(0.5f, 1f, 0.76f) : owned ? Color.white :
            ready ? new Color(1f, 0.83f, 0.53f) : new Color(0.77f, 0.81f, 0.89f);
    }

    private void Start()
    {
        if (!_forestButtonText) return;
        BindBonus(LocationType.Forest, _forestButtonText);
        BindBonus(LocationType.Desert, _desertButtonText);
        BindBonus(LocationType.IceWorld, _iceWorldButtonText);
        BindBonus(LocationType.Volcano, _volcanoButtonText);
        BindBonus(LocationType.Space, _spaceButtonText);
        Refresh();
    }

    private static void BindBonus(LocationType location, TMP_Text action)
    {
        if (!action) return;
        foreach (var text in action.transform.parent.GetComponentsInChildren<TMP_Text>(true))
        {
            if (!text.text.StartsWith("Income x")) continue;
            text.enableAutoSizing = true;
            text.text = "Income x" + LocationManager.MultiplierFor(location)
                .ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}