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

        _sfxVolume = PlayerPrefs.GetFloat("SFXVolume", .75f);
        _musicVolume = PlayerPrefs.GetFloat("MusicVolume", .35f);
        _soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        ApplyVolume();
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SFXVolume", _sfxVolume);
        ApplyVolume();
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MusicVolume", _musicVolume);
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
        if (_audioSource) _audioSource.volume = _soundEnabled ? Mathf.Clamp01(_sfxVolume) : 0f;
        if (_musicSource) _musicSource.volume = _soundEnabled ? Mathf.Clamp01(_musicVolume) : 0f;
    }

    private float _nextClick;
    private float _nextUpgrade;
    private void Play(AudioClip clip, float gain)
    {
        if (_audioSource && clip && _soundEnabled && _sfxVolume > 0)
            _audioSource.PlayOneShot(clip, gain);
    }

    public void PlayClick()
    {
        if (Time.unscaledTime < _nextClick) return;
        _nextClick = Time.unscaledTime + .045f;
        Play(_clickSound, .5f);
    }

    public void PlayUpgrade()
    {
        if (Time.unscaledTime < _nextUpgrade) return;
        _nextUpgrade = Time.unscaledTime + .1f;
        Play(_upgradeSound, .75f);
    }

    public void PlayCritical() => Play(_criticalSound, .7f);
    public void PlayLucky() => Play(_luckySound ? _luckySound : _criticalSound, .85f);
}