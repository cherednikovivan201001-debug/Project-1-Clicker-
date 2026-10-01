using TMPro;
using UnityEngine;

public class GameBalance : MonoBehaviour
{
    [SerializeField] private TMP_Text _balancedText;

    [SerializeField] private TMP_Text _incomeText;

    private void Update()
    {

        if (_balancedText == null || _incomeText == null)
            return;

        _balancedText.text =
     $"Balance: {NumberFormatter.FormatNumber(GameManager.Instance.MainCurrency)}";

        _incomeText.text =
            $"Income: +{NumberFormatter.FormatNumber(GameManager.Instance.CurrentIncome)}";
    }
}
