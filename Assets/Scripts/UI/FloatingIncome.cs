using TMPro;
using UnityEngine;


public class FloatingIncome : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private Vector3 _startPosition;
    private Color _normalColor;

    private void Awake()
    {
        _startPosition = transform.localPosition;
        _normalColor = _text.color;

        _text.text = "";
    }

    public void Show(long amount, ClickKind kind, int multiplier)
    {
        enabled = true;

        transform.localPosition = _startPosition;
        string formatted = NumberFormatter.FormatNumber(amount);
        _text.color = kind == ClickKind.Lucky ? new Color(1f, 0.8f, 0.15f, 1f)
            : kind == ClickKind.Critical || kind == ClickKind.SuperCritical ? new Color(1f, 0.5f, 0.2f, 1f) : _normalColor;
        _text.text = kind == ClickKind.Lucky ? "LUCKY x10!\n+" + formatted
            : kind == ClickKind.Critical || kind == ClickKind.SuperCritical ? "CRITICAL x" + multiplier + "!\n+" + formatted : "+" + formatted;


        _startTime = Time.unscaledTime;
    }

    private float _startTime;
    private void Update()
    {
        float t = Mathf.Clamp01((Time.unscaledTime - _startTime) / .6f);
        transform.localPosition = _startPosition + Vector3.up * (80f * t * (2f - t));
        _text.alpha = 1f - Mathf.InverseLerp(.55f, 1f, t);
        if (t >= 1f) enabled = false;
    }

    private void OnDisable()
    {
        _text.text = "";
        transform.localPosition = _startPosition;
    }
}