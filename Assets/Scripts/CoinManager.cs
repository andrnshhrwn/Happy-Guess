using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coinCount;
    public TextMeshProUGUI coinText;
    public void AddCoin(int amount)
    {
        coinCount += amount;
        if (coinText != null)
        {
            coinText.text = coinCount.ToString();
        }
    }
    public void SaveCoins()
    {
        int totalSavedCoins = PlayerPrefs.GetInt("TotalCoins", 0);

        totalSavedCoins += coinCount;

        PlayerPrefs.SetInt("TotalCoins", totalSavedCoins);
        PlayerPrefs.Save();
    }
}
