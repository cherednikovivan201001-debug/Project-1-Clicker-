using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Slider _sfxSlider;

    [SerializeField] private Slider _musicSlider;

    private void Start()
    {
        _sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        _musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();

        AudioManager.Instance.SetSFXVolume(volume);
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();

        AudioManager.Instance.SetMusicVolume(volume);
    }
}