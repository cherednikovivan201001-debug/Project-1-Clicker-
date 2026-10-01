using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;

    [SerializeField] private Image _Image;

    [SerializeField] private TMP_Text _costText;

    [SerializeField] private TMP_Text _levelText;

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

        int cost = GameManager.Instance.GetUpgradeCosts(_upgradeType);

        _costText.text = NumberFormatter.FormatNumber(cost);

        int level = GameManager.Instance.GetUpgradeLevel(_upgradeType);

        _levelText.text = $"Level: {level}";
    }

    public void Buy()
    {
      GameManager.Instance.RequestUpgrade(_upgradeType);
    }

}
