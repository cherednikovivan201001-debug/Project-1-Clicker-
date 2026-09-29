using UnityEngine;
using TMPro;

public class IncomeTracker : MonoBehaviour
{
    [SerializeField] private TMP_Text _tracker;

    private void Update()
    {
        _tracker.text = $"Поточний дохід - (GameManager.Instance?.CurrentIncome)";
    }
}
