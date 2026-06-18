using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
  [Header("UI Tutorial Panels")]
  [Tooltip("Panel petunjuk cara bergerak (menggunakan joystick/tombol)")]
  public GameObject moveTutorialPanel;

  [Tooltip("Panel petunjuk untuk mendekati peti dan menjawab kuis")]
  public GameObject chestTutorialPanel;

  private PlayerMovement playerMovement;
  private int tutorialStep = 0;

  void Start()
  {
    // 1. KEAMANAN LEVEL: Tutorial HANYA BOLEH JALAN di scene bernama "Level1"
    if (SceneManager.GetActiveScene().name != "Level1")
    {
      enabled = false;
      return;
    }

    // 2. DETEKSI INSTALASI BARU: Cek apakah player sudah pernah melewati tutorial sebelumnya
    // Jika nilai "SudahTutorial" adalah 1, artinya player sudah pernah baca.
    if (PlayerPrefs.GetInt("SudahTutorial", 0) == 1)
    {
      // Matikan semua panel tutorial (jika di editor lupa di-nonaktifkan)
      if (moveTutorialPanel != null) moveTutorialPanel.SetActive(false);
      if (chestTutorialPanel != null) chestTutorialPanel.SetActive(false);

      Debug.Log("<color=yellow><b>[TUTORIAL]</b> Player sudah pernah melewati tutorial. Script dimatikan.</color>");
      enabled = false; // Matikan script tutorial, player bisa langsung main secara normal
      return;
    }

    // 3. Cari komponen player di dalam scene jika lolos pengecekan di atas
    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
    if (playerObj != null)
    {
      playerMovement = playerObj.GetComponent<PlayerMovement>();
    }

    // Jalankan tutorial untuk pertama kalinya
    StartTutorial();
  }

  void StartTutorial()
  {
    tutorialStep = 1;

    // Hentikan pergerakan player agar fokus membaca tutorial
    if (playerMovement != null) playerMovement.enabled = false;

    // Munculkan panel pertama
    if (moveTutorialPanel != null) moveTutorialPanel.SetActive(true);
    if (chestTutorialPanel != null) chestTutorialPanel.SetActive(false);
  }

  public void NextTutorial()
  {
    if (tutorialStep == 1)
    {
      tutorialStep = 2;

      if (moveTutorialPanel != null) moveTutorialPanel.SetActive(false);
      if (chestTutorialPanel != null) chestTutorialPanel.SetActive(true);
    }
  }

  public void SelesaiTutorial()
  {
    tutorialStep = 0;

    // Matikan seluruh panel
    if (moveTutorialPanel != null) moveTutorialPanel.SetActive(false);
    if (chestTutorialPanel != null) chestTutorialPanel.SetActive(false);

    // Lepas kunci pergerakan player
    if (playerMovement != null) playerMovement.enabled = true;

    // ================= SIMPAN PENANDA PERMANEN =================
    // Set nilai menjadi 1 sebagai tanda bahwa tutorial sudah pernah diselesaikan
    PlayerPrefs.SetInt("SudahTutorial", 1);
    PlayerPrefs.Save();
    // ===========================================================

    Debug.Log("<color=lime><b>[TUTORIAL SUCCESS]</b> Tutorial selesai dicatat secara permanen!</color>");
    enabled = false;
  }
}