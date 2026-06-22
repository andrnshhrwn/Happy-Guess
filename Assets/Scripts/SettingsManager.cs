using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
  [Header("UI Toggle Elements")]
  public Toggle musicToggle;
  public Toggle soundToggle;

  [Header("Audio Sources")]
  [Tooltip("Tarik objek AudioSource Musik Latar (BGM) ke sini")]
  public AudioSource bgmAudioSource;

  [Header("UI Panel Reference")]
  [Tooltip("Tarik objek Game Object PanelSettings kamu ke sini")]
  public GameObject settingsPanel;

  void Start()
  {
    Time.timeScale = 1f;
    // 1. Ambil data pengaturan audio yang tersimpan (Default: 1 = ON)
    bool isMusicOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
    bool isSoundOn = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

    // 2. Set status visual toggle awal sesuai data PlayerPrefs
    if (musicToggle != null)
    {
      musicToggle.isOn = isMusicOn;
      // Hubungkan fungsi klik secara dinamis agar langsung mendeteksi perubahan
      musicToggle.onValueChanged.AddListener(delegate { OnMusicToggleChanged(); });
    }

    if (soundToggle != null)
    {
      soundToggle.isOn = isSoundOn;
      soundToggle.onValueChanged.AddListener(delegate { OnSoundToggleChanged(); });
    }

    // 3. Jalankan kondisi audio saat scene pertama kali dimuat
    ApplyMusicSettings(isMusicOn);
  }

  public void OpenPanel()
  {
    if (settingsPanel != null)
    {
      settingsPanel.SetActive(true); // Memunculkan panel settings

      // Opsional: Hentikan waktu game (pause) saat pengaturan dibuka
      Time.timeScale = 0f;
      Debug.Log("<color=cyan><b>[SETTINGS]</b> Panel dibuka, Game Di-Pause.</color>");
    }
  }

  public void ClosePanel()
  {
    if (settingsPanel != null)
    {
      settingsPanel.SetActive(false); // Menyembunyikan panel settings

      // Kembalikan waktu game menjadi normal berjalan kembali
      Time.timeScale = 1f;
      Debug.Log("<color=cyan><b>[SETTINGS]</b> Panel ditutup, Game Berlanjut.</color>");
    }
  }

  // ================= LOGIKA UTAMA MUSIK (BGM) =================
  public void OnMusicToggleChanged()
  {
    if (musicToggle == null) return;

    // Simpan status terbaru (1 = ON, 0 = OFF)
    PlayerPrefs.SetInt("MusicEnabled", musicToggle.isOn ? 1 : 0);
    PlayerPrefs.Save();

    ApplyMusicSettings(musicToggle.isOn);
    Debug.Log("<color=green><b>[SETTINGS]</b> Status Musik diubah ke: " + (musicToggle.isOn ? "ON" : "OFF") + "</color>");
  }

  void ApplyMusicSettings(bool isOn)
  {
    if (bgmAudioSource != null)
    {
      // Jika ON maka Mute = False (bersuara), Jika OFF maka Mute = True (senyap)
      bgmAudioSource.mute = !isOn;
    }
  }

  // ================= LOGIKA UTAMA SOUND EFFECT (SFX) =================
  public void OnSoundToggleChanged()
  {
    if (soundToggle == null) return;

    // Simpan status SFX ke PlayerPrefs (1 = ON, 0 = OFF)
    PlayerPrefs.SetInt("SoundEnabled", soundToggle.isOn ? 1 : 0);
    PlayerPrefs.Save();

    Debug.Log("<color=yellow><b>[SETTINGS]</b> Status Sound Effect diubah ke: " + (soundToggle.isOn ? "ON" : "OFF") + "</color>");
  }

  // ================= LOGIKA TOMBOL RESTART & QUIT =================
  public void RestartLevel()
  {
    Time.timeScale = 1f;
    string currentSceneName = SceneManager.GetActiveScene().name;
    SceneManager.LoadScene(currentSceneName);
  }

  public void QuitGame()
  {
    Time.timeScale = 1f;
    if (SceneManager.GetActiveScene().name != "MainMenu")
    {
      SceneManager.LoadScene("MainMenu");
    }
    else
    {
      Application.Quit();
    }
  }
}