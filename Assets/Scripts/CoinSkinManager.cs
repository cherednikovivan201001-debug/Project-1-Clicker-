using UnityEngine;
using UnityEngine.UI;

public enum CoinSkinType
{
    Default,
    Gold,
    Diamond,
    Fire,
    Galaxy
}

public class CoinSkinManager : MonoBehaviour
{
    private const string CoinSkinKey = "SelectedCoinSkin";


    [SerializeField] private Image _coinImage;
    [SerializeField] private Sprite _defaultSkin;
    [SerializeField] private Sprite _goldSkin;
    [SerializeField] private Sprite _diamondSkin;
    [SerializeField] private Sprite _fireSkin;
    [SerializeField] private Sprite _galaxySkin;

    public void SetSkin(CoinSkinType skinType)
    {
        Sprite selectedSkin = skinType switch
        {
            CoinSkinType.Default => _defaultSkin,
            CoinSkinType.Gold => _goldSkin,
            CoinSkinType.Diamond => _diamondSkin,
            CoinSkinType.Fire => _fireSkin,
            CoinSkinType.Galaxy => _galaxySkin,
            _ => _defaultSkin
        };

        _coinImage.sprite = selectedSkin;

        PlayerPrefs.SetInt(CoinSkinKey, (int)skinType);
        PlayerPrefs.Save();
    }

    public void SetDefaultSkin()
    {
        SetSkin(CoinSkinType.Default);
    }

    public void SetGoldSkin()
    {
        SetSkin(CoinSkinType.Gold);
    }

    public void SetDiamondSkin()
    {
        SetSkin(CoinSkinType.Diamond);
    }

    public void SetFireSkin()
    {
        SetSkin(CoinSkinType.Fire);
    }

    public void SetGalaxySkin()
    {
        SetSkin(CoinSkinType.Galaxy);
    }
    private void Start()
    {
        int savedSkin = PlayerPrefs.GetInt(CoinSkinKey, 0);
        SetSkin((CoinSkinType)savedSkin);
    }
}