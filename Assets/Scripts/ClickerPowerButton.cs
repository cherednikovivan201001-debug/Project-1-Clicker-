using TMPro;
using UnityEngine;

public class ClickPowerButton : MonoBehaviour
{
    [SerializeField] private TMP_Text _powerText;
    [SerializeField] private TMP_Text _costText;

    private void Update()
    {
        _powerText.text = "Power: " + GameManager.Instance.ClickPower;

        _costText.text = "Cost: " + 
            NumberFormatter.FormatNumber(GameManager.Instance.ClickPowerCost);
    }
}