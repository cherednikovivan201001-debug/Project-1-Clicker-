using UnityEngine;

public class RandomReward : MonoBehaviour
{
    [SerializeField] private GameObject _rewardButton;

    private float _timer;
    private float _nextRewardTime;

    private void Start()
    {
        _rewardButton.SetActive(false);
        SetNextRewardTime();
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _nextRewardTime)
        {
            _rewardButton.SetActive(true);
        }
    }

    private void SetNextRewardTime()
    {
        _timer = 0f;
        _nextRewardTime = Random.Range(30f, 90f);
    }
    public void ClaimReward()
    {
        int randomReward = Random.Range(0, 100);

        int rewardSeconds;

        if (randomReward < 50)
            rewardSeconds = 10;
        else if (randomReward < 80)
            rewardSeconds = 30;
        else if (randomReward < 95)
            rewardSeconds = 60;
        else
            rewardSeconds = 300;

        long incomePerSecond =
            GameManager.Instance.CurrentIncome / 2;

        long reward = incomePerSecond * rewardSeconds;

        GameManager.Instance.AddCurrency(reward);

        Debug.Log(
            "RANDOM REWARD: +" + reward +
            " (" + rewardSeconds + " seconds of income)"
        );

        _rewardButton.SetActive(false);

        SetNextRewardTime();
    }
}