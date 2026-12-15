using UnityEngine;
using TMPro;

public class CurrencyTracker : MonoBehaviour
{
    [SerializeField] private TMP_Text _tracker;

    private void Update()
    {
        _tracker.text = $"Зараз в кишені - (GameManager.Instance?.MainCurrency)";

    }
}