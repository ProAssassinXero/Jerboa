using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved data once when the game starts
        Save_Script.Load();
    }

    private void Start()
    {
        // Optional:
        // Initialize the current level here.
        RestartLevel();
    }

    public void FinishLevel()
    {
        Timer timer = FindFirstObjectByType<Timer>();

        if (timer != null)
        {
            timer.FinishLevel();
        }
    }

    public float GetCurrentPB()
    {
        return Save_Script.GetPB();
    }

    public void RestartLevel()
    {
        RespawnScript respawnScript = FindFirstObjectByType<RespawnScript>();
        Time.timeScale = 1;
        respawnScript.Restart();
    }

    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadLevel(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }
}