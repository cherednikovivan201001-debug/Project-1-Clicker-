using UnityEngine;


public class ClickerButton : MonoBehaviour
{
    private Vector3 _originalScale;

    [SerializeField] private FloatingIncome _floatingIncome;

    [SerializeField] private GameObject _criticalEffect;

    [SerializeField] private GameObject _luckyEffect;

    [SerializeField] private GameObject _superCriticalFlash;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private float _pressUntil, _criticalUntil, _luckyUntil, _flashUntil;
    private float _criticalDuration;

    public void OnClicker()
    {
        ClickStreakManager.Instance?.RegisterClick();
        var result = GameManager.Instance.PerformClick(Random.value);
        float now = Time.unscaledTime;
        switch (result.Kind)
        {
            case ClickKind.SuperCritical:
            case ClickKind.Critical:
                AudioManager.Instance?.PlayCritical();
                bool super = result.Kind == ClickKind.SuperCritical;
                if (super || now >= _criticalUntil || _criticalDuration < .5f)
                {
                    _criticalDuration = super ? .6f : .3f;
                    _criticalUntil = now + _criticalDuration;
                }
                if (super) _flashUntil = now + .18f;
                break;
            case ClickKind.Lucky:
                AudioManager.Instance?.PlayLucky();
                _luckyUntil = now + .5f;
                break;
            default:
                AudioManager.Instance?.PlayClick();
                break;
        }
        if (_floatingIncome) _floatingIncome.Show(result.Amount, result.Kind, result.Multiplier);
        _pressUntil = now + .1f;
        enabled = true;
    }

    private static void Animate(GameObject effect, float remaining, float duration, float end)
    {
        if (!effect) return;
        if (effect.activeSelf != (remaining > 0)) effect.SetActive(remaining > 0);
        if (remaining > 0)
            effect.transform.localScale = Vector3.one * Mathf.Lerp(end, .5f, remaining / duration);
    }

    private void Update()
    {
        float now = Time.unscaledTime;
        transform.localScale = _originalScale * (1f - .14f * Mathf.Clamp01((_pressUntil - now) * 10f));
        Animate(_criticalEffect, _criticalUntil - now, _criticalDuration, _criticalDuration > .5f ? 2f : 1.3f);
        Animate(_luckyEffect, _luckyUntil - now, .5f, 1.5f);
        Animate(_superCriticalFlash, _flashUntil - now, .18f, 1.5f);
        if (now >= _pressUntil && now >= _criticalUntil && now >= _luckyUntil && now >= _flashUntil)
            enabled = false;
    }

    private void OnDisable()
    {
        transform.localScale = _originalScale;
        _pressUntil = _criticalUntil = _luckyUntil = _flashUntil = 0;
        if (_criticalEffect) _criticalEffect.SetActive(false);
        if (_luckyEffect) _luckyEffect.SetActive(false);
        if (_superCriticalFlash) _superCriticalFlash.SetActive(false);
    }
}