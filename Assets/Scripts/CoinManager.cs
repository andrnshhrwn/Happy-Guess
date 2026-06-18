using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
  public int coinCount;
  public TextMeshProUGUI coinText;

  [Header("Audio Settings")]
  [Tooltip("Tarik komponen AudioSource yang ada di GameManager/CoinManager ke sini")]
  public AudioSource sfxAudioSource;
  [Tooltip("Masukkan file audio ting-ting koin ke sini")]
  public AudioClip coinSFX;

  void Start()
  {
    // Antisipasi jika lupa menarik AudioSource di Inspector, sistem mencari di objek yang sama
    if (sfxAudioSource == null)
    {
      sfxAudioSource = GetComponent<AudioSource>();
    }
  }

  public void AddCoin(int amount)
  {
    coinCount += amount;
    if (coinText != null)
    {
      coinText.text = coinCount.ToString();
    }

    bool isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

    if (isSoundEnabled && sfxAudioSource != null && coinSFX != null)
    {
      sfxAudioSource.PlayOneShot(coinSFX);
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
