using UnityEngine;
using TMPro;
using System.Collections;

public class MessageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _messageText;

    public static MessageUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        _messageText.text = "";
    }

    public void ShownotEnoughMoney()
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessage());
    }

    private IEnumerator ShowMessage()
    {
        _messageText.text = "Not enough money!";

        yield return new WaitForSeconds(1f);

        _messageText.text = "";
    }

}
