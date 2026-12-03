using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public MouseLaunching mouseLaunching;
    public Anchor_Point2 anchorPoint;
    public Rigidbody2D playerRb;
    public bool jumping;
    public bool returnToGround;
    public Vector2 highestPoint;
    public bool CanJump = true;
    public bool doubleJump;
    public float YVelocity;
    public float XVelocity;

    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float releaseJumpForce = -0.5f;
    public float fallForce = -2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        mouseLaunching = GetComponent<MouseLaunching>();
    }

    // Update is called once per frame
    void Update()
    {
        // Movement
        if (!mouseLaunching.isLaunched && !anchorPoint.anchorPointActive && !mouseLaunching.draggingLaunch)
        {
            if (Input.GetKey(KeyCode.A))
            {
                playerRb.AddForce(Vector2.left * moveSpeed, ForceMode2D.Impulse);
            }
            if (Input.GetKey(KeyCode.D))
            {
                playerRb.AddForce(Vector2.right * moveSpeed, ForceMode2D.Impulse);
            }
            playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -moveSpeed, moveSpeed);
        }

        // Jumping
        if (Input.GetKeyDown(KeyCode.Space) && CanJump && !jumping && !returnToGround && !anchorPoint.anchorPointActive)
        {
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumping = true;
            doubleJump = true;
        }

        if (Input.GetKeyDown(KeyCode.Space) && doubleJump)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumping = true;
        }

        // Jump Rules
        JumpRules();
    }

    void FixedUpdate()
    {
        XVelocity = playerRb.linearVelocityX;
        YVelocity = playerRb.linearVelocityY;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = false;
            returnToGround = false;
            highestPoint = transform.position;
        }
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = true;
            returnToGround = false;
        }
    }
    public void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = false;
            returnToGround = false;
        }
    }

    public void JumpRules()
    {
        // If the player releases the jump button, set the velocity to a small negative value
        if (Input.GetKeyUp(KeyCode.Space) && !returnToGround)
        {
            playerRb.linearVelocityY = releaseJumpForce;
            returnToGround = true;
        }
        // Find the highest point of the jump
        if (jumping && playerRb.linearVelocityY > 0)
        {
            highestPoint = transform.position;
        }
        // If the player is falling and has passed the highest point, set the velocity to a small negative value
        if (playerRb.linearVelocityY < 0 && !returnToGround)
        {
            playerRb.linearVelocityY = fallForce;
            returnToGround = true;
        }
    }
}
