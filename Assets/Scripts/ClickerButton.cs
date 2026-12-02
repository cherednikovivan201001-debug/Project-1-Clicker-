using UnityEngine;
using System.Collections;

public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    [SerializeField] private FloatingIncome _floatingIncome;

    [SerializeField] private ParticleSystem _criticalParticles;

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

            _criticalParticles.Play();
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
