using TMPro;
using UnityEngine;
using System.Collections;

public class FloatingIncome : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private Vector3 _startPosition;

    private void Awake()
    {
        _startPosition = transform.localPosition;

        _text.text = "";
    }

    public void Show(int amount, bool IsCritical)
    {
        StopAllCoroutines();

        transform.localPosition = _startPosition;
        _text.text = "+" + amount;

        if (IsCritical)
        {
            _text.text = "CRITICAL! \n+" + amount;
        }
        else
        {
            _text.text = "+" + amount;
        }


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