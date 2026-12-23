using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Slider _sfxSlider;

    [SerializeField] private Slider _musicSlider;

    private void OnEnable()
    {
        if (_sfxSlider) _sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", .75f));
        if (_musicSlider) _musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", .35f));
    }

    public void SetSFXVolume(float volume) => AudioManager.Instance?.SetSFXVolume(volume);
    public void SetMusicVolume(float volume) => AudioManager.Instance?.SetMusicVolume(volume);
    private void OnDisable() => PlayerPrefs.Save();
    private void OnApplicationPause(bool paused) { if (paused) PlayerPrefs.Save(); }
}