using UnityEngine;
using TMPro;

public class Finish_Script : MonoBehaviour
{

    public Timer timer_script;
    public GameObject FinishMenu;
    public TMP_Text TextBox;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Win");
            Time.timeScale = 0;
            FinishMenu.SetActive(true);
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            gameManager.FinishLevel();
            TextBox.text = "You Finished! Time: " + (Mathf.Round(timer_script._StopWatch*1000)/1000).ToString();
        }
    }
}
