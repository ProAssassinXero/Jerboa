using UnityEngine;
using UnityEngine.SceneManagement;

public class Next_Scene : MonoBehaviour
{
    public int currentScene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Exit") && currentScene == 5)
        {
            SceneManager.LoadScene(0);
        }
        else if (collision.gameObject.CompareTag("Exit"))
        {
            SceneManager.LoadScene(currentScene + 1);
        }
    }
}
