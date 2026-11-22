using UnityEngine;

public class LocationsUI : MonoBehaviour
{
    [SerializeField] private GameObject _locationsPanel;

    public void OpenPanel()
    {
        _locationsPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        _locationsPanel.SetActive(false);
    }

    public void SelectForest()
    {
        LocationManager.Instance.SelectLocation(LocationType.Forest);
    }
}