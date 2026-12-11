using UnityEngine;

public class Wall_Bounce : MonoBehaviour
{
    public Movement playerMovement;
    public MouseLaunching mouseLaunching;
    public float bounceForce = 700f;
    public float bounceUpForce = 500f;
    public bool bounceDirection;

    void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
        mouseLaunching = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLaunching>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (bounceDirection)
        {
            bounceForce = 700f;
        }
        else
        {
            bounceForce = -700f;
        }

        if (collision.gameObject.CompareTag("Player") && mouseLaunching.isLaunched)
        {
            playerMovement.playerRb.linearVelocity = new Vector2(0, 0);
            playerMovement.playerRb.AddForce(Vector2.up * bounceUpForce, ForceMode2D.Force);
            playerMovement.playerRb.AddForce(Vector2.left * bounceForce, ForceMode2D.Force);
        }
    }
}
