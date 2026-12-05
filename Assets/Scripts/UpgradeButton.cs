using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;

    [SerializeField] private Image _Image;

    [SerializeField] private TMP_Text _costText;

    [SerializeField] private TMP_Text _levelText;

    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private void Update()
    {
        bool canBuy = GameManager.Instance.CanBuyUpgrade(_upgradeType);

        if(canBuy)
        {
            _Image.color = Color.white;
        }
        else
        {
            _Image.color = new Color(0.35f, 0.35f, 0.35f, 1f);
        }

        long cost;

        if (GameManager.Instance.CurrentBuyMode == GameManager.BuyMode.X10)
        {
            cost = GameManager.Instance.GetUpgradeCostForAmount(_upgradeType, 10);
        }
        else
        {
            cost = GameManager.Instance.GetUpgradeCosts(_upgradeType);
        }

        _costText.text = GameManager.Instance.IsUpgradeMaxed(_upgradeType) ? "MAX" : NumberFormatter.FormatNumber(cost);

        int level = GameManager.Instance.GetUpgradeLevel(_upgradeType);

        _levelText.text = $"Level: {level}";
    }


    public void Buy()
    {
        bool canBuy = GameManager.Instance.CanBuyUpgrade(_upgradeType);

        if (!canBuy)
        {
            GameManager.Instance.RequestMultipleUpgrades(_upgradeType);
            return;
        }

        GameManager.Instance.RequestMultipleUpgrades(_upgradeType);

        StopAllCoroutines();
        StartCoroutine(PurchaseAnimation());
    }

    private IEnumerator PurchaseAnimation()
    {
        transform.localScale = _originalScale * 1.1f;

        yield return new WaitForSeconds(0.1f);

        transform.localScale = _originalScale;
    }

}
