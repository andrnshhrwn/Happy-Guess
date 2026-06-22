using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
  [Header("Settings")]
  public float scaleFactor = 0.9f;
  public float speed = 15f;
  private Vector3 initialScale;
  private Vector3 targetScale;

  [Header("Audio Settings (Tambahan)")]
  [Tooltip("Masukkan file audio klik pendek (.mp3/.wav) ke sini")]
  public AudioClip clickSFX;

  [Tooltip("Tarik komponen AudioSource pasif dari GameManager atau QuizManager ke sini. Jika dikosongkan, sistem akan mencari otomatis di GameManager.")]
  public AudioSource sfxAudioSource;

  void Awake()
  {
    initialScale = transform.localScale;
    targetScale = initialScale;
  }

  void Start()
  {
    // JIKA SLOT AUDIO SOURCE DI INSPECTOR KOSONG:
    // Sistem akan otomatis mencarinya di objek "GameManager" agar kamu tidak perlu drag-and-drop satu per satu
    if (sfxAudioSource == null)
    {
      GameObject gameManagerObj = GameObject.Find("GameManager");
      if (gameManagerObj != null)
      {
        sfxAudioSource = gameManagerObj.GetComponent<AudioSource>();
      }
    }
  }

  void Update()
  {
    // Menggunakan Time.unscaledDeltaTime agar animasi tombol tetap mulus 
    // meskipun game sedang di-pause (Time.timeScale = 0) saat panel settings terbuka!
    transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * speed);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    targetScale = initialScale * scaleFactor;

    // ===== LOGIKA SUARA KLIK DIMULAI DI SINI =====
    // Cek preferensi status Sound dari PlayerPrefs (1 = ON, 0 = OFF)
    bool isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

    if (isSoundEnabled && sfxAudioSource != null && clickSFX != null)
    {
      // PlayOneShot membuat suara klik langsung terpicu tanpa memotong audio lain
      sfxAudioSource.PlayOneShot(clickSFX);
    }
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    targetScale = initialScale;
  }
}