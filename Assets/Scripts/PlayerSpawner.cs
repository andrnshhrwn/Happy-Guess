using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
  public GameObject[] playerPrefabs;
  public Transform spawnPoint;
  void Start()
  {
    int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

    GameObject player = Instantiate(playerPrefabs[selectedIndex], spawnPoint.position, Quaternion.identity);
    CameraFollow camScript = Camera.main.GetComponent<CameraFollow>();
    if (camScript != null)
    {
      camScript.target = player.transform;
    }

    QuizManager quiz = Object.FindAnyObjectByType<QuizManager>();
    if (quiz != null)
    {
      // Cari script PlayerMovement yang menempel pada prefab player yang baru di-spawn
      PlayerMovement movementScript = player.GetComponent<PlayerMovement>();
      quiz.SetPlayerMovement(movementScript);
    }
  }
}
