using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public CharacterData[] allCharacters;
    public Button[] shopButtons;
    public GameObject[] bgCoinObjects;
    public TextMeshProUGUI[] buttonTexts;
    public TextMeshProUGUI totalCoinText;

    [Header("Panels & UI Control")]
    public GameObject shopPanel;
    public GameObject[] mainMenuButtons;

    void Start()
    {
        if (!PlayerPrefs.HasKey("SelectedCharacter"))
        {
            PlayerPrefs.SetInt("SelectedCharacter", 0);
            PlayerPrefs.SetInt("Unlocked_0", 1);
        }

        UpdateShopUI();
    }

    // buka tutup panel shop
    public void OpenShop()
    {
        shopPanel.SetActive(true);
        SetMainMenuActive(false);
        UpdateShopUI();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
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

    public void UpdateShopUI()
    {
        int coins = PlayerPrefs.GetInt("TotalCoins", 0);
        if (totalCoinText != null)
        {
            totalCoinText.text = coins.ToString();
        }

        int currentSelected = PlayerPrefs.GetInt("SelectedCharacter", 0);

        for (int i = 0; i < allCharacters.Length; i++)
        {
            bool isUnlocked = allCharacters[i].isUnlocked || PlayerPrefs.GetInt("Unlocked_" + i, 0) == 1;

            if (currentSelected == i)
            {
                buttonTexts[i].text = "USED";
                shopButtons[i].interactable = false;
                bgCoinObjects[i].SetActive(false);
            }
            else if (isUnlocked)
            {
                buttonTexts[i].text = "USE";
                shopButtons[i].interactable = true;
                bgCoinObjects[i].SetActive(false);
            }
            else
            {
                buttonTexts[i].text = "BUY " + allCharacters[i].price;
                shopButtons[i].interactable = true;
                bgCoinObjects[i].SetActive(true);
            }
        }
    }

    public void OnClickButton(int index)
    {
        int coins = PlayerPrefs.GetInt("TotalCoins", 0);
        bool isUnlocked = allCharacters[index].isUnlocked || PlayerPrefs.GetInt("Unlocked_" + index, 0) == 1;

        if (isUnlocked)
        {
            PlayerPrefs.SetInt("SelectedCharacter", index);
        }
        else
        {
            if (coins >= allCharacters[index].price)
            {
                coins -= allCharacters[index].price;
                PlayerPrefs.SetInt("TotalCoins", coins);
                PlayerPrefs.SetInt("Unlocked_" + index, 1);
                PlayerPrefs.SetInt("SelectedCharacter", index);
            }
        }

        PlayerPrefs.Save();
        UpdateShopUI();
    }
}