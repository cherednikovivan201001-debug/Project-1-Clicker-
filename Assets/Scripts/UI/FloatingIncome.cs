using TMPro;
using UnityEngine;
using System.Collections;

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
        StopAllCoroutines();

        transform.localPosition = _startPosition;
        string formatted = NumberFormatter.FormatNumber(amount);
        _text.color = kind == ClickKind.Lucky ? new Color(1f, 0.8f, 0.15f, 1f)
            : kind == ClickKind.Critical ? new Color(1f, 0.5f, 0.2f, 1f) : _normalColor;
        _text.text = kind == ClickKind.Lucky ? "LUCKY x10!\n+" + formatted
            : kind == ClickKind.Critical ? "CRITICAL x" + multiplier + "!\n+" + formatted : "+" + formatted;


            StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Vector3 start = _startPosition;
        Vector3 end = start + Vector3.up * 80f;

        float time = 0f;
        float duration = 0.6f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = time / duration;

            transform.localPosition =
                Vector3.Lerp(start, end, progress);

            yield return null;
        }

        _text.text = "";
        transform.localPosition = _startPosition;
    }
}
