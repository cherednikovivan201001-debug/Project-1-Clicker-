using UnityEngine;

public class AchievementsUI : MonoBehaviour
{
    [SerializeField] private GameObject _achievementsPanel;

    public void OpenPanel()
    {
        Debug.Log("OPEN ACHIEVEMENTS BUTTON CLICKED");

        _achievementsPanel.SetActive(true);

        _achievementsPanel.transform.SetAsLastSibling();

    }

    public void ClosePanel()
    {
        _achievementsPanel.SetActive(false);
    }
}