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

  [Header("Data Soal")]
  public QuestionData[] questions;
  private int currentQuestionIndex = 0;

  private PlayerMovement playerMovement;

  private float timeLeft = 30f;
  private bool isTimerRunning = false;
  private int totalCorrectAnswers = 0;
  private int totalQuestionsAnswered = 0;
  private TriggerQuest activeChest;

  void Start()
  {
    quizPanel.SetActive(false);
    if (winPanel != null) winPanel.SetActive(false);
    if (losePanel != null) losePanel.SetActive(false);
  }

  void Update()
  {
    if (isTimerRunning)
    {
      if (timeLeft > 0)
      {
        timeLeft -= Time.deltaTime;

        // 1. Tampilkan angka bulat ke UI Text (TMP)
        int secondsText = Mathf.CeilToInt(timeLeft);
        timerText.text = secondsText.ToString();

        // 2. Efek visual teks saat waktu kritis (Di bawah 5 detik)
        if (timeLeft <= 5f)
        {
          // Ubah warna teks menjadi merah mencolok
          timerText.color = Color.red;

          // Efek denyut (Pulse) teks membesar-mengecil menggunakan fungsi Sinus
          float scaleEffect = 1f + (Mathf.Sin(Time.time * 10f) * 0.15f);
          timerText.transform.localScale = new Vector3(scaleEffect, scaleEffect, 1f);
        }
        else
        {
          // Jika waktu masih aman, kembalikan warna ke putih dan ukuran normal (1)
          timerText.color = Color.white;
          timerText.transform.localScale = Vector3.one;
        }
      }
      else
      {
        // Reset ukuran teks ke normal sebelum panel ditutup
        timerText.transform.localScale = Vector3.one;

        isTimerRunning = false;
        EvaluateAnswer(-1); // Waktu habis = Salah
      }
    }
  }

  // Fungsi dipanggil dari script TriggerQuest milik peti
  public void OpenQuiz(TriggerQuest chest)
  {
    if (currentQuestionIndex >= questions.Length) return;

    activeChest = chest; // Catat peti yang aktif

    // Bekukan pergerakan player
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
      // Kodingan akan otomatis mencari komponen teks TMP yang ada di DALAM tombol tersebut
      answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.answers[i];

      int index = i;

      answerButtons[i].onClick.RemoveAllListeners();
      answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
    }

    timeLeft = 30f; // Reset waktu counter ke 30 detik sesuai GDD
    isTimerRunning = true;
  }

  void OnAnswerSelected(int selectedIndex)
  {
    isTimerRunning = false;
    EvaluateAnswer(selectedIndex);
  }

  void EvaluateAnswer(int selectedIndex)
  {
    // Cek kebenaran jawaban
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

    // Tutup panel soal
    quizPanel.SetActive(false);

    // Beritahu peti bahwa kuis beres agar UI Game Utama (Joystick) muncul lagi
    if (activeChest != null) activeChest.KuisSelesai();

    // Lepas kembali kontrol pergerakan player untuk cari chest berikutnya
    if (playerMovement != null) playerMovement.enabled = true;

    // Jika sudah menjawab total 3 chest (3 soal), saatnya penentuan lulus level
    if (totalQuestionsAnswered >= 3)
    {
      CheckLevelCondition();
    }
  }

  void CheckLevelCondition()
  {
    if (playerMovement != null) playerMovement.enabled = false;

    // Aturan GDD: Minimal menjawab 2 soal dengan benar dari total 3 chest
    if (totalCorrectAnswers >= 2)
    {
      if (winPanel != null) winPanel.SetActive(true);

      // 1. Ambil indeks level yang barusan diselesaikan
      int currentLevel = SceneManager.GetActiveScene().buildIndex;
      int nextLevel = currentLevel + 1;

      // 2. Ambil data progres tertinggi yang sudah pernah di-unlock pemain sebelumnya
      // Jika belum ada data sama sekali di PlayerPrefs, default-nya kita set ke level 1
      int highestUnlockedLevel = PlayerPrefs.GetInt("LevelUnlocked", 1);

      // 3. Cek apakah level selanjutnya beneran lebih tinggi dari rekor tertinggi pemain
      if (nextLevel > highestUnlockedLevel)
      {
        // Hanya simpan jika pemain beneran membuka level BARU
        PlayerPrefs.SetInt("LevelUnlocked", nextLevel);
        PlayerPrefs.Save();
        Debug.Log("Progres baru disimpan! Level unlocked berikutnya: " + nextLevel);
      }
      else
      {
        Debug.Log("Level ini sudah pernah kamu tamatkan sebelumnya. Progres tidak ditimpa. dengan level tertinggi : " + highestUnlockedLevel);
      }
    }
    else
    {
      if (losePanel != null) losePanel.SetActive(true);
    }
  }

  // Fungsi untuk tombol-tombol navigasi di Panel Win/Lose
  public void RetryLevel()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  }

  public void GoToMainMenu()
  {
    SceneManager.LoadScene("MainMenu");
  }
}