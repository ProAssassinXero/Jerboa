using UnityEngine;
using System.Collections;
using TMPro;
using System;

public class Timer : MonoBehaviour
{
    public float _StopWatch = 0f;

    public bool active { get; private set; }

    public TMP_Text text;
    public TMP_Text PBText;

    public Boolean Test;
    private Coroutine stopwatchCoroutine;


    private void Start()
    {
        ShowPB();
    }


    // START
    public void StartStopWatch()
    {
        if (active)
            return;

        active = true;

        stopwatchCoroutine = StartCoroutine(StopWatchFunc());
    }


    // TIMER
    private IEnumerator StopWatchFunc()
    {
        while (active)
        {
            _StopWatch += Time.deltaTime;

            text.text = _StopWatch.ToString("F3");

            yield return null;
        }

        stopwatchCoroutine = null;
    }


    // PAUSE
    public void Pause()
    {
        active = false;

        if (stopwatchCoroutine != null)
        {
            StopCoroutine(stopwatchCoroutine);
            stopwatchCoroutine = null;
        }
    }


    // RESTART
    public void Restart()
    {
        Pause();

        _StopWatch = 0f;

        text.text = "0.000";
    }


    // GET CURRENT TIME
    public float GetTime()
    {
        return _StopWatch;
    }


    // SHOW PB
    public void ShowPB()
    {
        float pb = Save_Script.GetPB();

        if (pb < 0f)
        {
            PBText.text = "";
        }
        else
        {
            PBText.text = pb.ToString("F3");
        }
    }


    // SAVE PB
    public void SavePB()
    {
        Save_Script.SavePB(_StopWatch);

        // Update PB text after saving
        ShowPB();
    }


    // FINISH LEVEL
    public void FinishLevel()
    {
        Pause();
        if (!Test)
        {
            SavePB();
        }
    }
}