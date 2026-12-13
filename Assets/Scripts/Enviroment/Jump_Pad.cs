using UnityEngine;

public class Jump_Pad : MonoBehaviour
{
    public Movement playerMovement;
    public MouseLaunching mouseLaunching;
    public Vector2 playerVelocity;
    public float jumpForce;
    public bool touch;
    public bool strongerJump;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
        mouseLaunching = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLaunching>();
    }

    // Update is called once per frame
    void Update()
    {
        // return the player to their true velocity if they are not touching the jump pad
        if (!touch)
        {
            playerVelocity = playerMovement.playerRb.linearVelocity;
        }

        // if the player is moving fast enough and touches the jump pad, they will get a stronger jump
        if ((playerMovement.playerRb.linearVelocityY <= -15 || playerMovement.playerRb.linearVelocityX <= -15) && touch)
        {
            strongerJump = true;
        }
        else if ((playerMovement.playerRb.linearVelocityY >= 15 || playerMovement.playerRb.linearVelocityX >= 15) && touch)
        {
            strongerJump = true;
        }

        // if the player is moving slow enough and touches the jump pad, they will get a normal jump
        if (touch && !strongerJump)
        {
            playerMovement.jumping = true;
            playerMovement.playerRb.linearVelocityY = jumpForce;
            playerMovement.playerRb.linearVelocityX = 0;
            strongerJump = false;
        }

        // if the player is moving fast enough and touches the jump pad, they will get a stronger jump
        if (touch && strongerJump)
        {
            playerMovement.playerRb.linearVelocityY = jumpForce * 2f;
            playerMovement.playerRb.linearVelocityX = 0;
            strongerJump = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touch = true;
            strongerJump = false;
            playerMovement.doubleJump = false;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touch = false;
            strongerJump = false;
        }
    }

}
