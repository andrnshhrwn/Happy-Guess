using UnityEngine;

public class Spikes : MonoBehaviour
{
  [Header("Audio Settings")]
  [Tooltip("Masukkan suara player terkena duri / tertusuk (.mp3/.wav)")]
  public AudioClip hitSFX;

  [Tooltip("Tarik komponen AudioSource pasif dari GameManager ke sini secara manual")]
  public AudioSource sfxAudioSource;

  void Start()
  {
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    // Karena collider ada di child, trigger akan diteruskan ke parent ini.
    if (collision.CompareTag("Player"))
    {
      PlayerMovement player = collision.GetComponent<PlayerMovement>();

      if (player != null)
      {
        // JIKA PLAYER SUDAH PROSES MATI/KALAH, CUEKIN! Jangan mental berkali-kali
        if (player.ApakahSudahMati())
        {
          return;
        }

        // 1. Mainkan suara tertusuk terlebih dahulu jika fitur Sound dinyalakan
        bool isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        if (isSoundEnabled && sfxAudioSource != null && hitSFX != null)
        {
          sfxAudioSource.PlayOneShot(hitSFX);
        }

        // 2. Jalankan fungsi terkena jebakan di script Player
        player.TerkenaDuri();
      }
    }
  }
}