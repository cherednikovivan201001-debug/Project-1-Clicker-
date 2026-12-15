using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBehaviour : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;

    [SerializeField] private Button _button;

    [SerializeField] private TMP_Text _text;

    [SerializeField] private TMP_Text _balancedText;

    public void OnButtonClick()
    {
        GameManager.Instance.RequestUpgrade(_type);
    }
    private void Update()
    {
        //Debug.Log($"GameManager: {GameManager.Instance}");

        //Debug.Log($"Button: {_button}");

        //Debug.Log($"Text: {_text}");

        //bool isInteracticable = GameManager.Instance.IsUpgradeAffoedable(_type);

        ////_button.interactable = isInteracticable;

        //_text.text = $"{_type.ToString()} \n Cost - {GameManager.Instance.UpgradeCosts(_type)}";
    }

}
