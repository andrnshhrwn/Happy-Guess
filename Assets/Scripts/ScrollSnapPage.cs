using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // WAJIB DIKASIH untuk mengatur komponen TextMeshPro

public class ScrollSnapPage : MonoBehaviour
{
  // Membuat struktur data baru agar rapi di Inspector
  [System.Serializable]
  public struct LevelButtonData
  {
    public Button buttonObj;         // Tombol utamanya
    public GameObject levelTextTMP;  // Objek Teks Angka Level (TextMeshPro)
    public GameObject lockImageObj;  // Objek Gambar Gembok
  }

  [Header("Komponen Scroll")]
  public ScrollRect scrollRect;

  [Header("Pengaturan Halaman")]
  public int totalPages = 3;
  private int currentPage = 0;

  [Header("Tombol Navigasi")]
  public GameObject prevButton;
  public GameObject nextButton;

  [Header("Indikator Bulatan (Dots)")]
  public Image[] dots;
  public Sprite activeDotSprite;
  public Sprite inactiveDotSprite;

  [Header("Sistem Routing Level & Gembok Visual")]
  [Tooltip("Masukkan data tombol, teks, dan gemboknya secara berurutan.")]
  public LevelButtonData[] allLevelButtons;

  private float[] pagePositions;
  private bool isTargeting = false;
  private float targetPosition;
  public float snapSpeed = 10f;

  private Button prevBtnComponent;
  private Button nextBtnComponent;

  void Start()
  {
    pagePositions = new float[totalPages];
    for (int i = 0; i < totalPages; i++)
    {
      pagePositions[i] = (float)i / (totalPages - 1);
    }

    prevBtnComponent = prevButton.GetComponent<Button>();
    nextBtnComponent = nextButton.GetComponent<Button>();

    if (prevBtnComponent != null) prevBtnComponent.onClick.AddListener(GoToPreviousPage);
    if (nextBtnComponent != null) nextBtnComponent.onClick.AddListener(GoToNextPage);

    // Jalankan sistem routing sekaligus atur visual angka/gembok
    SetupLevelRouting();

    UpdateUI();
  }

  void Update()
  {
    if (isTargeting)
    {
      scrollRect.horizontalNormalizedPosition = Mathf.Lerp(scrollRect.horizontalNormalizedPosition, targetPosition, Time.deltaTime * snapSpeed);

      if (Mathf.Abs(scrollRect.horizontalNormalizedPosition - targetPosition) < 0.001f)
      {
        scrollRect.horizontalNormalizedPosition = targetPosition;
        isTargeting = false;
      }
    }
  }

  public void GoToNextPage()
  {
    if (currentPage < totalPages - 1)
    {
      currentPage++;
      MoveToPage(currentPage);
    }
  }

  public void GoToPreviousPage()
  {
    if (currentPage > 0)
    {
      currentPage--;
      MoveToPage(currentPage);
    }
  }

  void MoveToPage(int pageIndex)
  {
    targetPosition = pagePositions[pageIndex];
    isTargeting = true;
    UpdateUI();
  }

  void UpdateUI()
  {
    if (prevBtnComponent != null) prevBtnComponent.interactable = (currentPage > 0);
    if (nextBtnComponent != null) nextBtnComponent.interactable = (currentPage < totalPages - 1);

    for (int i = 0; i < dots.Length; i++)
    {
      if (dots[i] != null)
      {
        if (i == currentPage) dots[i].sprite = activeDotSprite;
        else dots[i].sprite = inactiveDotSprite;
      }
    }
  }

  void SetupLevelRouting()
  {
    // Ambil data rekor unlock level dari PlayerPrefs
    int levelUnlocked = PlayerPrefs.GetInt("LevelUnlocked", 1);

    for (int i = 0; i < allLevelButtons.Length; i++)
    {
      int levelNumber = i + 1;

      if (allLevelButtons[i].buttonObj != null)
      {
        // Daftarkan fungsi pindah scene
        allLevelButtons[i].buttonObj.onClick.RemoveAllListeners();
        allLevelButtons[i].buttonObj.onClick.AddListener(() => ChangeSceneToLevel(levelNumber));

        // LOGIKA PENENTUAN: LEVEL TERKUNCI ATAU TERBUKA
        if (levelNumber > levelUnlocked)
        {
          // KONDISI LEVEL TERKUNCI:
          allLevelButtons[i].buttonObj.interactable = false; // Tombol tidak bisa diklik

          if (allLevelButtons[i].lockImageObj != null)
            allLevelButtons[i].lockImageObj.SetActive(true);  // Gembok MUNCUL

          if (allLevelButtons[i].levelTextTMP != null)
            allLevelButtons[i].levelTextTMP.SetActive(false); // Teks Angka SEMBUNYI
        }
        else
        {
          // KONDISI LEVEL TERBUKA:
          allLevelButtons[i].buttonObj.interactable = true;  // Tombol bisa diklik

          if (allLevelButtons[i].lockImageObj != null)
            allLevelButtons[i].lockImageObj.SetActive(false); // Gembok SEMBUNYI

          if (allLevelButtons[i].levelTextTMP != null)
            allLevelButtons[i].levelTextTMP.SetActive(true);  // Teks Angka MUNCUL
        }
      }
    }
  }

  public void ChangeSceneToLevel(int levelIndex)
  {
    string targetSceneName = "Level" + levelIndex;
    Debug.Log("<color=green><b>[ROUTING]</b> Berhasil pindah ke Scene: " + targetSceneName + "</color>");
    SceneManager.LoadScene(targetSceneName);
  }
}