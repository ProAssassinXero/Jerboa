using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Boolean Enablend;
    public Boolean Debounce = false;

    public GameObject canvas;

    // Update is called once per frame
    public void canvasFunc()
    {
        Debounce = !Debounce;
        if (Debounce)
        {
            Time.timeScale =0;

        }
        else
        {
            Time.timeScale =1;
        }
        canvas.SetActive(Debounce);
    }

    void Update()
    {
        if (Enablend)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
               canvasFunc(); 
            }
        }
    }
}
