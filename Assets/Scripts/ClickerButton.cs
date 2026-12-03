using UnityEngine;
using System.Collections;

public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    [SerializeField] private FloatingIncome _floatingIncome;

    [SerializeField] private GameObject _criticalEffect;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void OnClicker()
    {
        Debug.Log("COIN CLICK WORKS");

        ClickResult result = GameManager.Instance.PerformClick(Random.value);

        if (result.Kind == ClickKind.Critical)
        {
            Debug.Log("Critical x" + result.Multiplier + ": " + result.Amount);
            AudioManager.Instance.PlayCritical();

            StartCoroutine(ShowCriticalEffect());
        }
        else if (result.Kind == ClickKind.Lucky)
        {
            Debug.Log("Lucky x" + result.Multiplier + ": " + result.Amount);
            AudioManager.Instance.PlayLucky();
        }
        else
        {
            AudioManager.Instance.PlayClick();
        }


        _floatingIncome.Show(result.Amount, result.Kind, result.Multiplier);
 
        StartCoroutine(ClickerAnimation());
    }

    private IEnumerator ClickerAnimation()
    {
        transform.localScale = _originalScale * 0.85f;

        yield return new WaitForSeconds(0.08f);

        transform.localScale = _originalScale;
    }

    private IEnumerator ShowCriticalEffect()
    {
        _criticalEffect.SetActive(true);

        _criticalEffect.transform.localScale = Vector3.one * 0.5f;

        float time = 0f;
        float duration = 0.3f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = time / duration;

            _criticalEffect.transform.localScale =
                Vector3.Lerp(Vector3.one * 0.5f, Vector3.one * 1.3f, progress);

            yield return null;
        }

        _criticalEffect.SetActive(false);
    }
}

