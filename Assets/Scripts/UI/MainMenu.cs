using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _settingsPanel;

    [SerializeField] private GameObject _menuPanel;
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        Debug.Log("EXIT BUTTON WORKS");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

    public void OpenSettings()
    {
        Debug.Log("OPEN SETTINGS");

        _menuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        Debug.Log("BACK WORKS");

        _settingsPanel.SetActive(false);
        _menuPanel.SetActive(true);
    }
}