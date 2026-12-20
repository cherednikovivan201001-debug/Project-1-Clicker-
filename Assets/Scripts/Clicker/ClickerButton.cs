using UnityEngine;
using System.Collections;

public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    [SerializeField] private FloatingIncome _floatingIncome;

    [SerializeField] private GameObject _criticalEffect;

    [SerializeField] private GameObject _luckyEffect;

    [SerializeField] private GameObject _superCriticalFlash;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void OnClicker()
    {
        //Debug.Log("COIN CLICK WORKS");

        ClickStreakManager.Instance?.RegisterClick();

        ClickResult result = GameManager.Instance.PerformClick(Random.value);

        if (result.Kind == ClickKind.SuperCritical)
        {
            //Debug.Log("SUPER CRITICAL x" + result.Multiplier + ": " + result.Amount);
            AudioManager.Instance.PlayCritical();
            StartCoroutine(ShowSuperCriticalEffect());
            StartCoroutine(ShowSuperCriticalFlash());
        }
        else if (result.Kind == ClickKind.Critical) 
        {
            //Debug.Log("Critical x" + result.Multiplier + ": " + result.Amount);
            AudioManager.Instance.PlayCritical();

            StartCoroutine(ShowCriticalEffect());
        }
        else if (result.Kind == ClickKind.Lucky)
        {
            //Debug.Log("Lucky x" + result.Multiplier + ": " + result.Amount);
            AudioManager.Instance.PlayLucky();

            StartCoroutine(ShowLuckyEffect());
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

    private IEnumerator ShowSuperCriticalEffect()
    {
        _criticalEffect.SetActive(true);
        _criticalEffect.transform.localScale = Vector3.one * 0.5f;

        float time = 0f;
        float duration = 0.7f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float progress = time / duration;

            _criticalEffect.transform.localScale =
                Vector3.Lerp(Vector3.one * 0.5f, Vector3.one * 2f, progress);

            yield return null;
        }

        _criticalEffect.SetActive(false);
    }

    private IEnumerator ShowLuckyEffect()
    {
        _luckyEffect.SetActive(true);

        _luckyEffect.transform.localScale = Vector3.one * 0.4f;

        float time = 0f;
        float duration = 0.5f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = time / duration;

            _luckyEffect.transform.localScale =
                Vector3.Lerp(Vector3.one * 0.4f, Vector3.one * 1.5f, progress);

            yield return null;
        }

        _luckyEffect.SetActive(false);
    }

    private IEnumerator ShowSuperCriticalFlash()
    {
        _superCriticalFlash.SetActive(true);

        _superCriticalFlash.transform.localScale = Vector3.one * 0.5f;

        float time = 0f;
        float duration = 0.25f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = time / duration;

            _superCriticalFlash.transform.localScale =
                Vector3.Lerp(Vector3.one * 0.5f, Vector3.one * 1.5f, progress);

            yield return null;
        }

        _superCriticalFlash.SetActive(false);
    }
}

