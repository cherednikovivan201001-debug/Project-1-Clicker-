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
        

        int income = GameManager.Instance.CurrentIncome;

        bool isCritical = Random.value < 0.1f; // 10% chance for critical hit

        if (isCritical)
        {
            income *= 2; // Double the income for critical hit
            Debug.Log("Critical Hit! Income doubled to: " + income);

            AudioManager.Instance.PlayCritical(); 
        }
        else
        {
            AudioManager.Instance.PlayClick();
        }
            GameManager.Instance.AddCurrency(income);

            GameManager.Instance.RegisterClick();


        _floatingIncome.Show(income, isCritical);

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