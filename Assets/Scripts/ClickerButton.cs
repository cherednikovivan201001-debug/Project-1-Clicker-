using UnityEngine;
using System.Collections;

public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    [SerializeField] private FloatingIncome _floatingIncome;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void OnClicker()
    {
        Debug.Log("COIN CLICK WORKS");

        ClickResult result = GameManager.Instance.PerformClick(Random.value);

        bool isCritical = result.Kind != ClickKind.Normal;

        if (isCritical)
        {
            Debug.Log(result.Kind + " x" + result.Multiplier + ": " + result.Amount);

            AudioManager.Instance.PlayCritical(); 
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
