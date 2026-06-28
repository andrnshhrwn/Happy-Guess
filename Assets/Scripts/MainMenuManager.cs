using UnityEngine;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
  public GameObject registrationPanel;
  public GameObject faqPanel;
  public GameObject selectLevelPanel;
  public GameObject[] mainMenuButtons;
  public TextMeshProUGUI totalCoinText;

  public void Start()
  {
    // 1. Logika Registrasi Nama Bawaan Kamu
    if (PlayerPrefs.HasKey("PlayerName"))
    {
      if (registrationPanel != null)
      {
        registrationPanel.SetActive(false);
        SetMainMenuActive(true);
      }
    }
    else
    {
      if (registrationPanel != null)
      {
        registrationPanel.SetActive(true);
        SetMainMenuActive(false);
      }
    }
  }

  void Update()
  {
    int coins = PlayerPrefs.GetInt("TotalCoins", 0);
    if (coins == 0)
    {
      coins = 0;
      totalCoinText.text = coins.ToString();
    }
    else
    {
      totalCoinText.text = coins.ToString();
    }
  }

  public void Play()
  {
    if (PlayerPrefs.HasKey("PlayerName"))
    {
      selectLevelPanel.SetActive(true);
      SetMainMenuActive(false);
    }
    else
    {
      Debug.LogWarning("Pemain harus mengisi nama sebelum bermain!");
      if (registrationPanel != null)
      {
        registrationPanel.SetActive(true);
        SetMainMenuActive(false);
      }
    }
  }

  public void openFAQ()
  {
    faqPanel.SetActive(true);
    SetMainMenuActive(false);
  }

  public void closeFaq()
  {
    faqPanel.SetActive(false);
    SetMainMenuActive(true);
  }

  public void closePanelLevel()
  {
    selectLevelPanel.SetActive(false);
    SetMainMenuActive(true);
  }

  void SetMainMenuActive(bool state)
  {
    if (mainMenuButtons == null) return;
    foreach (GameObject btn in mainMenuButtons)
    {
      if (btn != null) btn.SetActive(state);
    }
  }
}