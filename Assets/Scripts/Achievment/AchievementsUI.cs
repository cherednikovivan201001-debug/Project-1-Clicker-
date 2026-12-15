using TMPro;
using UnityEngine;

public class AchievementsUI : MonoBehaviour
{
    [SerializeField] private GameObject _achievementsPanel;
    [SerializeField] private TMP_Text[] _milestoneTexts;

    private AchievementManager _manager;

    public bool IsOpen => _achievementsPanel != null && _achievementsPanel.activeInHierarchy;

    public void OpenPanel()
    {
        if (_achievementsPanel == null)
            return;

        _achievementsPanel.SetActive(true);
        _achievementsPanel.transform.SetAsLastSibling();

        Unsubscribe();
        _manager = AchievementManager.Instance;
        if (_manager != null)
        {
            _manager.ProgressChanged += Refresh;
            Refresh();
        }
    }

    public void ClosePanel()
    {
        Unsubscribe();
        if (_achievementsPanel != null)
            _achievementsPanel.SetActive(false);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (_manager != null)
            _manager.ProgressChanged -= Refresh;
        _manager = null;
    }

    private void Refresh()
    {
        if (!IsOpen || _milestoneTexts == null)
            return;

        int count = Mathf.Min(_milestoneTexts.Length, AchievementManager.Milestones.Count);
        for (int i = 0; i < count; i++)
        {
            TMP_Text label = _milestoneTexts[i];
            if (label == null)
                continue;

            var achievement = AchievementManager.Milestones[i];
            label.text = _manager.IsUnlocked(achievement)
                ? $"{achievement.Name}\nUNLOCKED ({achievement.Target} clicks)"
                : $"{achievement.Name}\n{_manager.TotalClicks} / {achievement.Target} clicks";
        }
    }
}
