// using UnityEngine;

// public class PlayerSpawner : MonoBehaviour
// {
//   public GameObject[] playerPrefabs;
//   public Transform spawnPoint;
//   void Start()
//   {
//     int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

//     GameObject player = Instantiate(playerPrefabs[selectedIndex], spawnPoint.position, Quaternion.identity);
//     CameraFollow camScript = Camera.main.GetComponent<CameraFollow>();
//     if (camScript != null)
//     {
//       camScript.target = player.transform;
//     }

//     QuizManager quiz = Object.FindAnyObjectByType<QuizManager>();
//     if (quiz != null)
//     {
//       // Cari script PlayerMovement yang menempel pada prefab player yang baru di-spawn
//       PlayerMovement movementScript = player.GetComponent<PlayerMovement>();
//       quiz.SetPlayerMovement(movementScript);
//     }
//   }
// }

using UnityEngine;
using UnityEngine.InputSystem; // WAJIB TAMBAHKAN INI DI PALING ATAS

public class PlayerSpawner : MonoBehaviour
{
  public GameObject[] playerPrefabs;
  public Transform spawnPoint;

  [Header("Cinemachine Settings")]
  public CameraFollow camScript;

  void Start()
  {
    int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

    // 1. Spawn player sesuai karakter yang dipilih
    GameObject player = Instantiate(playerPrefabs[selectedIndex], spawnPoint.position, Quaternion.identity);

    // 2. UPDATE CINEMACHINE TARGET SECARA DINAMIS
    if (camScript != null)
    {
      camScript.SetNewTarget(player.transform);
    }
    else
    {
      Debug.LogError("CameraFollow script belum dimasukkan ke Inspector PlayerSpawner!");
    }

    // 3. FIX ERROR PLAYER INPUT: Paksa semua On-Screen Controls di UI untuk membaca Player yang baru lahir
    PlayerInput spawnedPlayerInput = player.GetComponent<PlayerInput>();
    if (spawnedPlayerInput != null)
    {
      // Menggunakan penulisan Unity 6 yang bersih dari warning deprecated
      var onScreenControls = Object.FindObjectsByType<UnityEngine.InputSystem.OnScreen.OnScreenControl>(FindObjectsInactive.Include);
      foreach (var control in onScreenControls)
      {
        control.gameObject.SetActive(false);
        control.gameObject.SetActive(true);
      }
    }
    else
    {
      Debug.LogWarning("PENTING: Komponen PlayerInput belum dipasang di Prefab Player Anda!");
    }

    // Logika QuizManager kamu tetap aman di bawah ini
    QuizManager quiz = Object.FindAnyObjectByType<QuizManager>();
    if (quiz != null)
    {
      PlayerMovement movementScript = player.GetComponent<PlayerMovement>();
      quiz.SetPlayerMovement(movementScript);
    }
  }
}