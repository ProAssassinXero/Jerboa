
using UnityEngine;
using UnityEngine.UI;

public class RestartButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        button.onClick.AddListener(OnRestartClicked);
    }

    private void OnRestartClicked()
    {
        Finish_Script finish_Script = FindFirstObjectByType<Finish_Script>();
        finish_Script.FinishMenu.SetActive(false);
        GameManager.Instance.RestartLevel();
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnRestartClicked);
    }
}
