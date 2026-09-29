
using UnityEngine;
using System.Collections;

public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void OnClicker()
    {
        GameManager.Instance.AddCurrency();

        StopAllCoroutines();
        StartCoroutine(ClickerAnimation());
    }

    private IEnumerator ClickerAnimation()
    {
        transform.localScale = _originalScale * 0.85f;

        yield return new WaitForSeconds(0.08f);

        transform.localScale = _originalScale;
    }
}