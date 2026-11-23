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

    public void OpenPanel()
    {
        _locationsPanel.SetActive(true);
        UpdateAllLocationsUI();
    }

    public void ClosePanel()
    {
        _locationsPanel.SetActive(false);
    }

    public void SelectForest()
    {
        LocationManager.Instance.SelectLocation(LocationType.Forest);
    }
    private void UpdateForestUI()
    {
        if (LocationManager.Instance.CurrentLocation == LocationType.Forest)
        {
            _forestButtonText.text = "SELECTED";
        }
        else
        {
            _forestButtonText.text = "SELECT";
        }

        UpdateAllLocationsUI();


    }

    public void BuyDesert()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Desert))
        {
            LocationManager.Instance.UnlockLocation(LocationType.Desert);
        }
        else
        {
            LocationManager.Instance.SelectLocation(LocationType.Desert);
        }

        UpdateAllLocationsUI();
    }

    public void BuyIceWorld()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.IceWorld))
        {
            LocationManager.Instance.UnlockLocation(LocationType.IceWorld);
        }
        else
        {
            LocationManager.Instance.SelectLocation(LocationType.IceWorld);
        }

        UpdateAllLocationsUI();
    }

    public void BuyVolcano()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Volcano))
        {
            LocationManager.Instance.UnlockLocation(LocationType.Volcano);
        }
        else
        {
            LocationManager.Instance.SelectLocation(LocationType.Volcano);
        }

        UpdateAllLocationsUI();
    }

    public void BuySpace()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Space))
        {
            LocationManager.Instance.UnlockLocation(LocationType.Space);
        }
        else
        {
            LocationManager.Instance.SelectLocation(LocationType.Space);
        }

        UpdateAllLocationsUI();
    }

    private void UpdateDesertUI()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Desert))
        {
            _desertButtonText.text = "BUY - 100B";
        }
        else if (LocationManager.Instance.CurrentLocation == LocationType.Desert)
        {
            _desertButtonText.text = "SELECTED";
        }
        else
        {
            _desertButtonText.text = "SELECT";
        }
    }

    private void UpdateIceWorldUI()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.IceWorld))
        {
            _iceWorldButtonText.text = "BUY - 1T";
        }
        else if (LocationManager.Instance.CurrentLocation == LocationType.IceWorld)
        {
            _iceWorldButtonText.text = "SELECTED";
        }
        else
        {
            _iceWorldButtonText.text = "SELECT";
        }
    }

    private void UpdateVolcanoUI()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Volcano))
        {
            _volcanoButtonText.text = "BUY - 10T";
        }
        else if (LocationManager.Instance.CurrentLocation == LocationType.Volcano)
        {
            _volcanoButtonText.text = "SELECTED";
        }
        else
        {
            _volcanoButtonText.text = "SELECT";
        }
    }

    private void UpdateSpaceUI()
    {
        if (!LocationManager.Instance.IsLocationUnlocked(LocationType.Space))
        {
            _spaceButtonText.text = "BUY - 100T";
        }
        else if (LocationManager.Instance.CurrentLocation == LocationType.Space)
        {
            _spaceButtonText.text = "SELECTED";
        }
        else
        {
            _spaceButtonText.text = "SELECT";
        }
    }

    private void UpdateAllLocationsUI()
    {
        UpdateForestUI();
        UpdateDesertUI();
        UpdateIceWorldUI();
        UpdateVolcanoUI();
        UpdateSpaceUI();
    }

}