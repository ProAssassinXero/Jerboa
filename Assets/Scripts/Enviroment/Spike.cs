using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Spike : MonoBehaviour
{
    public GameObject deathScreen;

    public void Start()
    {
        deathScreen = GameObject.FindGameObjectWithTag("DeathScreen");
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            deathScreen.GetComponent<Image>().enabled = true;
            deathScreen.transform.localScale = new Vector3(Mathf.Lerp(deathScreen.transform.localScale.x, 10f,  Time.deltaTime * 0.5f), deathScreen.transform.localScale.y, deathScreen.transform.localScale.z);
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
