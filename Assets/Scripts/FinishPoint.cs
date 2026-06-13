using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPoint : MonoBehaviour
{
    public CoinManager cm;
    public string namaSceneMenu = "MainMenu";

    void Start()
    {
        cm = GameObject.Find("GameManager").GetComponent<CoinManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (cm != null)
            {
                cm.SaveCoins();
            }

            collision.GetComponent<PlayerMovement>().enabled = false;
            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            Invoke("BalikKeMenu", 1f);
        }
    }

    void BalikKeMenu()
    {
        SceneManager.LoadScene(namaSceneMenu);
    }
}