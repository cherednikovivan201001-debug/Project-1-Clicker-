using UnityEngine;

public class CoinSkinSettings : MonoBehaviour
{
    private const string CoinSkinKey = "SelectedCoinSkin";

    public void SetDefaultSkin()
    {
        SaveSkin(CoinSkinType.Default);
    }

    public void SetGoldSkin()
    {
        SaveSkin(CoinSkinType.Gold);
    }

    public void SetDiamondSkin()
    {
        SaveSkin(CoinSkinType.Diamond);
    }

    public void SetFireSkin()
    {
        SaveSkin(CoinSkinType.Fire);
    }

    public void SetGalaxySkin()
    {
        SaveSkin(CoinSkinType.Galaxy);
    }

    private void SaveSkin(CoinSkinType skinType)
    {
        PlayerPrefs.SetInt(CoinSkinKey, (int)skinType);
        PlayerPrefs.Save();
    }
}