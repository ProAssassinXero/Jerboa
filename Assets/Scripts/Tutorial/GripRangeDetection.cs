using UnityEngine;
using TMPro;

public class GripRangeDetection : MonoBehaviour
{
    public TextMeshPro pressDownText;
    public int playerInteractionCounter;
    public int playerInteractionLimit = 10;

    public void Start()
    {
        pressDownText.gameObject.SetActive(false);
    }

    public void Update()
    {
        if (playerInteractionCounter >= playerInteractionLimit)
        {
            gameObject.SetActive(false);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pressDownText.gameObject.SetActive(true);
            Time.timeScale = 0.5f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pressDownText.gameObject.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
