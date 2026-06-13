using UnityEngine;
using System.Collections;

public class TriggerQuest : MonoBehaviour
{
  [Header("UI to Hide")]
  public GameObject[] uiGameUtama;

  [Header("Chest Settings")]
  private bool isOpened = false;
  public float jedaAnimasi = 0.5f;

  private Animator anim;
  private QuizManager quizManager;
  void Start()
  {
    anim = GetComponent<Animator>();
    quizManager = Object.FindAnyObjectByType<QuizManager>();
  }

  private void OnDisable()
  {
    StopAllCoroutines();
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Player") && !isOpened)
    {
      if (anim != null)
      {
        isOpened = true;
        anim.SetBool("Open", true);
        StartCoroutine(BukaPanelSetelahAnimasi());
      }
      else
      {
        isOpened = true;
        MulaiKuis();
      }
    }
  }

  IEnumerator BukaPanelSetelahAnimasi()
  {
    yield return new WaitForSeconds(jedaAnimasi);
    MulaiKuis();
  }

  void MulaiKuis()
  {
    SetUIGameUtama(false);

    if (quizManager != null)
    {
      quizManager.OpenQuiz(this);
    }
  }

  public void KuisSelesai()
  {
    SetUIGameUtama(true);

    GetComponent<Collider2D>().enabled = false;
  }

  void SetUIGameUtama(bool status)
  {
    if (uiGameUtama == null) return;

    foreach (GameObject ui in uiGameUtama)
    {
      if (ui != null) ui.SetActive(status);
    }
  }
}