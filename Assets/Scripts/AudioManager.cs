using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource _audioSource;

    [SerializeField] private AudioClip _clickSound;
    [SerializeField] private AudioClip _upgradeSound;
    [SerializeField] private AudioClip _criticalSound;

    private void Awake()
    {
        Instance = this;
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
