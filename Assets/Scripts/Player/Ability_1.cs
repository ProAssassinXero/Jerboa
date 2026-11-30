using UnityEngine;
using System.Collections;

public class Ability_1 : MonoBehaviour
{
    public Movement playerMovement;
    public bool touchingAbility_1;
    public bool holded;
    public float holdTime = 1f;

    private void Update()
    {
        if (Input.GetKey(KeyCode.E) && touchingAbility_1)
        {
            holdTime += (0.1f * Time.deltaTime);
        }
        if ((!Input.GetKey(KeyCode.E) || !touchingAbility_1) && !holded)
        {
            holded = false;
            holdTime = 0f;
        }
        if (holdTime >= 0.1f)
        {
            holded = true;
            holdTime = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Breakable"))
        {
            if (!holded)
            {
                playerMovement.playerRb.linearVelocityY = 0;
            }
            else
            {
                Destroy(other.gameObject);
                holded = false;
                holdTime = 0f;
            }
        }
    }
}
