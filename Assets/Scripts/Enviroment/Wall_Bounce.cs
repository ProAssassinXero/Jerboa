using UnityEngine;

public class Wall_Bounce : MonoBehaviour
{
    public Movement playerMovement;
    public float playerDirection;
    public MouseLaunching mouseLaunching;
    public float bounceForce = 20;
    public float bounceUpForce = 30;
    public bool bounceDirection;

    void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
        mouseLaunching = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLaunching>();
    }

    private void Update()
    {
        if (playerMovement.playerRb.linearVelocity.x != 0)
        {
            playerDirection = playerMovement.playerRb.linearVelocity.x;
            playerDirection = Mathf.Clamp(playerDirection, -1f, 1f);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && mouseLaunching.isLaunched)
        {
            playerMovement.playerRb.linearVelocityY = bounceUpForce - (Mathf.Abs(playerMovement.playerRb.linearVelocity.y) * 0.5f);
            playerMovement.playerRb.linearVelocityX = bounceForce * -playerDirection;
        }
    }
}
