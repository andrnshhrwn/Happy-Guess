using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
  public GameObject registrationPanel;
  public GameObject selectLevelPanel;
  public GameObject[] mainMenuButtons;
  public TextMeshProUGUI totalCoinText;

  public void Start()
  {
    if (PlayerPrefs.HasKey("PlayerName"))
    {
      if (registrationPanel != null)
        registrationPanel.SetActive(false);
    }
    else
    {
      if (registrationPanel != null)
        registrationPanel.SetActive(true);
    }
  }

  void Update()
  {
    int coins = PlayerPrefs.GetInt("TotalCoins", 0);
    totalCoinText.text = coins.ToString();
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
      if (registrationPanel != null) registrationPanel.SetActive(true);
    }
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