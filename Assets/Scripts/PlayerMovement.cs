using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
  public InputSystem_Actions actions;
  private Animator anim;

  public float speed;
  public float jumpForce;
  public Transform groundCheckTransform;
  public float groundCheckRadius;
  public LayerMask groundLayer;
  bool isGrounded;
  float move;
  SpriteRenderer spriteRenderer;
  Rigidbody2D rb;
  public CoinManager cm;

  [Header("Spikes Settings")]
  [Tooltip("Kekuatan pentalan ke atas saat player tertusuk duri")]
  public float knockbackForce = 5f;
  private bool isDead = false;

  private void Awake()
  {
    actions = new InputSystem_Actions();
    anim = GetComponent<Animator>();
  }

  void OnEnable()
  {
    if (actions == null) actions = new InputSystem_Actions();

    actions.Player.Enable();
    actions.Player.Move.performed += Movement;
    actions.Player.Jump.performed += Jumping;

    actions.Player.Move.canceled += Movement;
    actions.Player.Jump.canceled += Jumping;
  }

  void OnDisable()
  {
    if (actions != null)
    {
      actions.Player.Disable();
      actions.Player.Move.performed -= Movement;
      actions.Player.Jump.performed -= Jumping;

      actions.Player.Move.canceled -= Movement;
      actions.Player.Jump.canceled -= Jumping;
    }

    move = 0f;

    if (anim != null)
    {
      anim.SetBool("run", false);
    }

    if (rb != null)
    {
      rb.linearVelocityX = 0f;
      rb.linearVelocityY = 0f;
    }
  }

  void Movement(InputAction.CallbackContext ctx)
  {
    move = ctx.ReadValue<Vector2>().x;
    anim.SetBool("run", move != 0);
  }

  void Jumping(InputAction.CallbackContext ctx)
  {
    if (ctx.performed)
    {
      if (isGrounded)
      {
        rb.linearVelocityY = jumpForce;
        isGrounded = false;
        anim.SetBool("grounded", false);
        anim.SetTrigger("jump");
      }
    }
  }

  private void Start()
  {
    rb = GetComponent<Rigidbody2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    cm = GameObject.Find("GameManager").GetComponent<CoinManager>();
  }

  private void Update()
  {
    bool physicalCheck = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer);
    if (rb.linearVelocityY <= 0.1f)
    {
      isGrounded = physicalCheck;
    }
    rb.linearVelocityX = move * speed;
    if (move > 0) spriteRenderer.flipX = false;
    else if (move < 0) spriteRenderer.flipX = true;
    anim.SetBool("grounded", isGrounded);
  }

  void OnDrawGizmosSelected()
  {
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.CompareTag("Coin"))
    {
      Destroy(collision.gameObject);

      if (cm != null)
      {
        cm.AddCoin(1);
      }
      else
      {
        cm = GameObject.Find("GameManager").GetComponent<CoinManager>();
        cm.AddCoin(1);
      }
    }
  }

  public bool ApakahSudahMati()
  {
    return isDead;
  }

  public void TerkenaDuri()
  {
    // 1. KUNCI UTAMA: Jika sudah dalam proses mati, potong jalur kodingan di bawahnya secara mutlak!
    if (isDead) return;

    isDead = true;
    Debug.Log("<color=red><b>[HAZARD]</b> Player menyentuh duri! Memanggil Lose Panel...</color>");

    // 2. Matikan status grounded dan paksa animasi lari mati agar tidak terjadi bentrokan logika gerak fisik
    isGrounded = false;
    if (anim != null)
    {
      anim.SetBool("run", false);
      anim.SetBool("grounded", false);
    }

    // 3. Matikan input system saat itu juga agar nahanan tombol dari player tidak dibaca oleh sistem
    if (actions != null)
    {
      actions.Player.Disable();
    }

    // 4. Berikan efek pentalan ke atas (Knockback) sebanyak satu kali secara instan
    if (rb != null)
    {
      rb.linearVelocity = Vector2.zero; // Bersihkan sisa kecepatan lari lama
      rb.linearVelocityY = knockbackForce; // Lempar ke atas
    }

    // 5. Nonaktifkan script ini agar fungsi Update() berhenti mengecek ground-checker di bawah kaki player
    this.enabled = false;

    // 6. Hubungi QuizManager untuk mengurus tampilan kekalahan
    QuizManager quizManager = Object.FindAnyObjectByType<QuizManager>();
    if (quizManager != null)
    {
      // Beri jeda 0.5 detik agar efek karakter terpental ke atas kelihatan estetik dulu sebelum ditutup panel
      StartCoroutine(TampilkanLosePanelDenganJeda(quizManager, 0.5f));
    }
    else
    {
      Debug.LogError("[ERROR] QuizManager tidak ditemukan! Gagal memunculkan Lose Panel.");
    }
  }

  private System.Collections.IEnumerator TampilkanLosePanelDenganJeda(QuizManager manager, float delay)
  {
    yield return new WaitForSeconds(delay);

    // CATATAN: Variabel isDead TIDAK BOLEH di-reset menjadi false di sini 
    // agar player terkunci aman sampai scene di-reload ulang oleh tombol Retry.

    // 1. Munculkan Lose Panel milik QuizManager
    if (manager.losePanel != null) manager.losePanel.SetActive(true);

    // 2. Ambil preferensi pengaturan musik dan suara dari PlayerPrefs
    bool isMusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
    bool isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

    // 3. AUDIO DUCKING: Mengecilkan volume Musik Latar (BGM) menjadi 10%
    if (isMusicEnabled && manager.bgmAudioSource != null)
    {
      manager.bgmAudioSource.volume = 0.1f;
    }

    // 4. PLAY SFX: Mainkan suara kalah (Lose Jingle) lewat speaker QuizManager
    if (isSoundEnabled && manager.sfxAudioSource != null && manager.loseSFX != null)
    {
      manager.sfxAudioSource.PlayOneShot(manager.loseSFX);
    }

    // 5. REKAP KOIN: Tampilkan total koin yang didapatkan di level ini ke teks layar kalah
    if (cm != null && manager.winCoinLose != null)
    {
      manager.winCoinLose.text = cm.coinCount.ToString();
      cm.SaveCoins(); // Simpan koin secara permanen ke memori lokal
    }
  }
}