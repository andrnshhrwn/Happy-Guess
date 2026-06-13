using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RegistManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject registrationPanel;
    public TMP_InputField nameInputField;
    public Button confirmButton;

    [Header("Main Menu Elements")]
    public GameObject[] mainMenuButtons;
    void Start()
    {
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            ShowMainMenu();
        }
        else
        {
            registrationPanel.SetActive(true);
            SetMainMenuActive(false);
        }
    }

    public void SaveName()
    {
        string inputName = nameInputField.text;

        if (!string.IsNullOrEmpty(inputName))
        {
            PlayerPrefs.SetString("PlayerName", inputName);
            PlayerPrefs.Save();

            ShowMainMenu();
        }
        else
        {
            Debug.Log("Nama tidak boleh kosong!");
        }
    }

    void ShowMainMenu()
    {
        registrationPanel.SetActive(false);
        SetMainMenuActive(true);
    }

    void SetMainMenuActive(bool state)
    {
        if (mainMenuButtons == null) return;
        foreach (GameObject btn in mainMenuButtons)
        {
            btn.SetActive(state);
        }
    }

    public void OpenInfoPanel()
    {
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            string savedName = PlayerPrefs.GetString("PlayerName");

            nameInputField.text = savedName;
        }

        registrationPanel.SetActive(true);

        SetMainMenuActive(false);
    }

    public void TutupPanel(GameObject panel)
    {
        if (panel != null)
        {
            ShowMainMenu();
        }
    }
}
