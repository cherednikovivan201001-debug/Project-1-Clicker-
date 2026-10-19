using TMPro;
using UnityEngine;

public class ClickPowerButton : MonoBehaviour
{
    [SerializeField] private TMP_Text _powerText;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private TMP_Text _levelText;

    private void Update()
    {
        if (_levelText != null)
        {
            _levelText.text = "Level: " + GameManager.Instance.ClickPowerLevel;
        }

        _powerText.text = "Power: " + GameManager.Instance.ClickPower;

        _costText.text = "Cost: " + 
            NumberFormatter.FormatNumber(GameManager.Instance.ClickPowerCost);
    }
}
