using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ClickPowerButton : MonoBehaviour
{
    [SerializeField] private TMP_Text _powerText;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private TMP_Text _levelText;

    private Image _image;

    private Vector3 _originalScale;


    private void Awake()
    {
        _image = GetComponent<Image>();

        _originalScale = transform.localScale;
    }

    private void Update()
    {
        bool canBuy = !GameManager.Instance.IsClickPowerMaxed &&
            GameManager.Instance.MainCurrency >= GameManager.Instance.ClickPowerCost;
        _image.color = canBuy ? Color.white : new Color(0.35f, 0.35f, 0.35f, 1f);

        if (_levelText != null)
        {
            _levelText.text = "Level: " + GameManager.Instance.ClickPowerLevel;
        }

        _powerText.text = "Power: " + GameManager.Instance.ClickPower;

        _costText.text = GameManager.Instance.IsClickPowerMaxed ? "MAX" : "Cost: " +
            NumberFormatter.FormatNumber(GameManager.Instance.ClickPowerCost);
    }

    public void PlayUpgradeAnimation()
    {
        StopAllCoroutines();
        StartCoroutine(UpgradeAnimation());
    }

    private IEnumerator UpgradeAnimation()
    {
        transform.localScale = _originalScale * 0.85f;

        yield return new WaitForSeconds(0.08f);

        transform.localScale = _originalScale;
    }
}
