using TMPro;
using UnityEngine;

public class GameBalance : MonoBehaviour
{
    [SerializeField] private TMP_Text _balancedText;

    [SerializeField] private TMP_Text _incomeText;

    private void Update()
    {

        if (_balancedText == null || _incomeText == null || GameManager.Instance == null)
            return;

        Debug.Log("CURRENT INCOME = " + GameManager.Instance.CurrentIncome);

        _balancedText.text =
     $"Balance: {NumberFormatter.FormatNumber(GameManager.Instance.MainCurrency)}";

        _incomeText.text =
            $"Passive: +{NumberFormatter.FormatNumber(GameManager.Instance.CurrentIncome)} / {GameManager.Instance.IncomeIntervalSeconds:0.#}s" +
            (GameManager.Instance.IncomeMultiplier > 1 ? " (x2)" : "");
    }
}
