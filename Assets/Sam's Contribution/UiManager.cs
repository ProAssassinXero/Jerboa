using UnityEngine;

public class UiManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OpenUi(GameObject NewUi)
    {
        NewUi.SetActive(true);
        
    }
    public void DisableUi(GameObject OldUi)
    {
        OldUi.SetActive(false);
    }
}
