using UnityEngine;
using System.Collections;

public class DecayScript : MonoBehaviour
{
    public SpriteRenderer Sprite;
    public RespawnScript respawnScript;
    public Timer Timer_Script;

    public float DecayTime = 20f;

    private Coroutine decayCoroutine;


    public void Reset()
    {
        
        // Stop the current decay
        if (decayCoroutine != null)
        {
            StopCoroutine(decayCoroutine);
            decayCoroutine = null;
        }


        // Reset sprite to full opacity
        Color color = Sprite.color;
        color.a = 1f;
        Sprite.color = color;
        Timer_Script.Pause();
        Timer_Script.Restart();
        
    }


    public void Decaystart()
    {
        // Don't allow multiple decay timers
        if (decayCoroutine != null)
        {
            StopCoroutine(decayCoroutine);
        }

         Timer_Script.StartStopWatch();
        decayCoroutine = StartCoroutine(DecayTimer());
       
    }


    private IEnumerator DecayTimer()
    {
        float timer = 0f;


        while (timer < DecayTime)
        {
            timer += Time.deltaTime;


            // 1 → 0 over the decay duration
            float alpha =
                1f - (timer / DecayTime);


            Color color = Sprite.color;
            color.a = alpha;
            Sprite.color = color;


            yield return null;
        }


        // Make sure it reaches exactly zero
        Color finalColor = Sprite.color;
        finalColor.a = 0f;
        Sprite.color = finalColor;


        decayCoroutine = null;


        // Time ran out → respawn
        respawnScript.Restart();
    }
}
