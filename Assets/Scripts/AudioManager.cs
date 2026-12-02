using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource _audioSource;

    [SerializeField] private AudioSource _musicSource;

    [SerializeField] private AudioClip _clickSound;

    [SerializeField] private AudioClip _upgradeSound;

    [SerializeField] private AudioClip _criticalSound;

    [SerializeField] private AudioClip _luckySound;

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
        if (_audioSource != null)
        {
            _audioSource.volume = _soundEnabled ? _sfxVolume : 0f;
        }

        if (_musicSource != null)
        {
            _musicSource.volume = _soundEnabled ? _musicVolume : 0f;
        }
    }

    public void PlayClick()
    {
        if (_audioSource != null && _clickSound != null)
        {
            _audioSource.PlayOneShot(_clickSound);
        }
    }

    public void PlayUpgrade()
    {
        if (_audioSource != null && _upgradeSound != null)
        {
            _audioSource.PlayOneShot(_upgradeSound);
        }
    }

    public void PlayCritical()
    {
        if (_audioSource != null && _criticalSound != null)
        {
            _audioSource.PlayOneShot(_criticalSound);
        }
    }

    public void PlayLucky()
    {
        if (_audioSource != null && _luckySound != null)
        {
            _audioSource.PlayOneShot(_luckySound);
        }
    }
}
