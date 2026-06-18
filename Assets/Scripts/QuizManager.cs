using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class QuestionData
{
  public Sprite questionImage;
  public string questionText;
  public string[] answers = new string[3];
  public int correctAnswerIndex;
}

public class QuizManager : MonoBehaviour
{
  [Header("UI Master Panels")]
  public GameObject quizPanel;
  public GameObject winPanel;
  public GameObject losePanel;

  [Header("UI Soal Elements")]
  public Image questionImageUI;
  public TextMeshProUGUI questionTextUI;
  public Button[] answerButtons;

  [Header("UI Timer Elements")]
  public TextMeshProUGUI timerText;

  [Header("UI Score & Coin Elements")]
  [Tooltip("Tarik komponen TextMeshPro untuk menampilkan koin di Win Panel ke sini")]
  public TextMeshProUGUI winCoinText;
  public TextMeshProUGUI winCoinLose;
  [Tooltip("Tarik komponen TextMeshPro untuk menampilkan poin di Win Panel ke sini")]
  public TextMeshProUGUI winPointText;

  [Header("Data Soal")]
  public QuestionData[] questions;
  private int currentQuestionIndex = 0;

  private PlayerMovement playerMovement;

  private float timeLeft = 30f;
  private bool isTimerRunning = false;
  private int totalCorrectAnswers = 0;
  private int totalQuestionsAnswered = 0;
  private TriggerQuest activeChest;

  // Variabel internal untuk mereferensikan CoinManager di level
  private CoinManager coinManager;

  // ===== TAMBAHAN KOMPONEN AUDIO WIN/LOSE =====
  [Header("Audio Settings")]
  [Tooltip("Tarik komponen AudioSource yang ada di objek QuizManager ke sini")]
  public AudioSource sfxAudioSource;
  public AudioClip winSFX;
  public AudioClip loseSFX;

  [Tooltip("Tarik objek AudioSource Musik Latar (BGM) ke sini untuk efek ducking")]
  public AudioSource bgmAudioSource;

  void Start()
  {
    quizPanel.SetActive(false);
    if (winPanel != null) winPanel.SetActive(false);
    if (losePanel != null) losePanel.SetActive(false);

    // Cari otomatis CoinManager yang ada di GameManager saat level dimulai
    GameObject gameManagerObj = GameObject.Find("GameManager");
    if (gameManagerObj != null)
    {
      coinManager = gameManagerObj.GetComponent<CoinManager>();
    }

    // Antisipasi kalau lupa narik AudioSource di Inspector, sistem akan mencari otomatis di objek yang sama
    if (sfxAudioSource == null)
    {
      sfxAudioSource = GetComponent<AudioSource>();
    }
  }

  void Update()
  {
    if (isTimerRunning)
    {
      if (timeLeft > 0)
      {
        timeLeft -= Time.deltaTime;

        int secondsText = Mathf.CeilToInt(timeLeft);
        timerText.text = secondsText.ToString();

        if (timeLeft <= 5f)
        {
          timerText.color = Color.red;
          float scaleEffect = 1f + (Mathf.Sin(Time.time * 10f) * 0.15f);
          timerText.transform.localScale = new Vector3(scaleEffect, scaleEffect, 1f);
        }
        else
        {
          timerText.color = Color.white;
          timerText.transform.localScale = Vector3.one;
        }
      }
      else
      {
        timerText.transform.localScale = Vector3.one;
        isTimerRunning = false;
        EvaluateAnswer(-1); // Waktu habis = Salah
      }
    }
  }

  public void OpenQuiz(TriggerQuest chest)
  {
    if (currentQuestionIndex >= questions.Length) return;

    activeChest = chest;

    if (playerMovement != null) playerMovement.enabled = false;

    quizPanel.SetActive(true);
    DisplayQuestion();
  }

  public void SetPlayerMovement(PlayerMovement movement)
  {
    playerMovement = movement;
    Debug.Log("Player Movement berhasil didaftarkan secara dinamis ke QuizManager!");
  }

  void DisplayQuestion()
  {
    QuestionData q = questions[currentQuestionIndex];
    questionImageUI.sprite = q.questionImage;
    questionTextUI.text = q.questionText;

    for (int i = 0; i < answerButtons.Length; i++)
    {
      answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.answers[i];
      int index = i;
      answerButtons[i].onClick.RemoveAllListeners();
      answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
    }

    timeLeft = 30f;
    isTimerRunning = true;
  }

  void OnAnswerSelected(int selectedIndex)
  {
    isTimerRunning = false;
    EvaluateAnswer(selectedIndex);
  }

  void EvaluateAnswer(int selectedIndex)
  {
    if (selectedIndex == questions[currentQuestionIndex].correctAnswerIndex)
    {
      totalCorrectAnswers++;
      Debug.Log("Jawaban Benar, Mantap!");
    }
    else
    {
      Debug.Log("Jawaban Salah atau Waktu Habis!");
    }

    totalQuestionsAnswered++;
    currentQuestionIndex++;

    quizPanel.SetActive(false);

    if (activeChest != null) activeChest.KuisSelesai();

    if (playerMovement != null)
    {
      Rigidbody2D rb = playerMovement.GetComponent<Rigidbody2D>();
      if (rb != null)
      {
        rb.linearVelocity = Vector2.zero;
      }

      playerMovement.enabled = true;
    }

    if (totalQuestionsAnswered >= 3)
    {
      CheckLevelCondition();
    }
  }

  void CheckLevelCondition()
  {
    if (playerMovement != null) playerMovement.enabled = false;

    // Ambil data status Sound dari PlayerPrefs (1 = Menyala, 0 = Mati)
    bool isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
    bool isMusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

    if (totalCorrectAnswers >= 2)
    {
      if (winPanel != null) winPanel.SetActive(true);

      if (isMusicEnabled && bgmAudioSource != null)
      {
        bgmAudioSource.volume = 0.2f; // Kecilkan volume BGM jadi 20% saja
      }

      // ===== PLAY AUDIO WIN =====
      if (isSoundEnabled && sfxAudioSource != null && winSFX != null)
      {
        sfxAudioSource.PlayOneShot(winSFX);
      }

      // 1. Hitung & Tampilkan poin (1 jawaban benar = 5 poin)
      int totalPointsEarned = totalCorrectAnswers * 5;
      if (winPointText != null)
      {
        winPointText.text = totalPointsEarned.ToString();
      }

      // 2. LOGIKA KOREKSI: Tampilkan koin yang DIDAPAT DI LEVEL INI SAJA
      if (coinManager != null)
      {
        if (winCoinText != null)
        {
          winCoinText.text = coinManager.coinCount.ToString();
        }

        coinManager.SaveCoins();
      }

      // 3. FIX: Sistem Unlock Level Menggunakan Nama Scene (Jauh Lebih Akurat)
      string currentSceneName = SceneManager.GetActiveScene().name;
      string levelNumberStr = currentSceneName.Replace("Level", "");

      int currentLevelNum = 1;
      if (int.TryParse(levelNumberStr, out currentLevelNum))
      {
        int nextLevel = currentLevelNum + 1;
        int highestUnlockedLevel = PlayerPrefs.GetInt("LevelUnlocked", 1);

        if (nextLevel > highestUnlockedLevel)
        {
          PlayerPrefs.SetInt("LevelUnlocked", nextLevel);
          PlayerPrefs.Save();
          Debug.Log("<color=green><b>[SUCCESS]</b> Progres disimpan! Level yang terbuka sekarang: Level " + nextLevel + "</color>");
        }
        else
        {
          Debug.Log("Level ini sudah pernah diselesaikan. Rekor tertinggi tetap: Level " + highestUnlockedLevel);
        }
      }
      else
      {
        Debug.LogError("Gagal Unlock Level Otomatis! Pastikan format nama scene kamu beneran 'Level1', 'Level2' dst tanpa spasi!");
      }
    }
    else
    {
      if (losePanel != null) losePanel.SetActive(true);

      if (isMusicEnabled && bgmAudioSource != null)
      {
        bgmAudioSource.volume = 0.1f; // BGM Kalah bisa dibuat lebih pelan lagi (10%) agar dramatis
      }

      // ===== PLAY AUDIO LOSE =====
      if (isSoundEnabled && sfxAudioSource != null && loseSFX != null)
      {
        sfxAudioSource.PlayOneShot(loseSFX);
      }

      if (coinManager != null)
      {
        if (winCoinLose != null)
        {
          winCoinLose.text = coinManager.coinCount.ToString();
        }

        coinManager.SaveCoins();
      }
    }
  }

  public void RetryLevel()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  }

  public void GoToMainMenu()
  {
    SceneManager.LoadScene("MainMenu");
  }

  public void NextLevel()
  {
    string currentSceneName = SceneManager.GetActiveScene().name;
    string levelNumberStr = currentSceneName.Replace("Level", "");

    int currentLevelNum = 1;
    if (int.TryParse(levelNumberStr, out currentLevelNum))
    {
      int nextLevelNum = currentLevelNum + 1;
      string targetSceneName = "Level" + nextLevelNum;

      int highestUnlockedLevel = PlayerPrefs.GetInt("LevelUnlocked", 1);

      if (nextLevelNum <= highestUnlockedLevel)
      {
        Debug.Log("<color=cyan><b>[LOAD SCENE]</b> Berhasil validasi PlayerPrefs! Berpindah menuju " + targetSceneName + "</color>");
        SceneManager.LoadScene(targetSceneName);
      }
      else
      {
        Debug.LogWarning("[PREVENTED] Player mencoba masuk ke " + targetSceneName + " tetapi level tersebut masih terkunci di PlayerPrefs!");
      }
    }
    else
    {
      Debug.LogError("[ERROR NEXT LEVEL] Gagal mendeteksi angka pada nama scene saat ini! Pastikan nama scene kamu 'Level1', 'Level2' tanpa spasi.");
    }
  }
}