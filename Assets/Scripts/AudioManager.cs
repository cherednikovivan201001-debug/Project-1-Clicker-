using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource _audioSource;

    [SerializeField] private AudioSource _musicSource;

    [SerializeField] private AudioClip _clickSound;
    [SerializeField] private AudioClip _upgradeSound;
    [SerializeField] private AudioClip _criticalSound;

    private float _sfxVolume = 1f;
    private float _musicVolume = 1f;

    private bool _soundEnabled = true;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        _musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        _soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        ApplyVolume();
    }

    public void SetSFXVolume(float volume)
{
    Debug.Log("SFX SAVED: " + volume);

    PlayerPrefs.SetFloat("SFXVolume", volume);
    PlayerPrefs.Save();
}

    public void SetMusicVolume(float volume)
    {
        _musicVolume = volume;

        PlayerPrefs.SetFloat("MusicVolume", volume);

        ApplyVolume();
    }

    public void SetSoundEnabled(bool enabled)
    {
        _soundEnabled = enabled;

        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);

        ApplyVolume();
    }

    private void ApplyVolume()
    {
        _audioSource.volume = _soundEnabled ? _sfxVolume : 0f;

        _musicSource.volume = _soundEnabled ? _musicVolume : 0f;
    }

    public void PlayClick()
    {
        _audioSource.PlayOneShot(_clickSound);
    }

    public void PlayUpgrade()
    {
        _audioSource.PlayOneShot(_upgradeSound);
    }

    public void PlayCritical()
    {
        _audioSource.PlayOneShot(_criticalSound);
    }
}
