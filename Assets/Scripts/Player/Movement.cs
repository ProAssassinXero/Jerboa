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
    public bool doneDoubleJump;

    public float moveSpeed = 10f;
    public float jumpForce = 8f;
    public float releaseJumpForce = -0.5f;
    public float fallForce = -2f;

    [Header("Player Parts")]

    public bool movingLeft;
    public bool movingRight;
    public bool jumping_FU;
    public bool doubleJump_FU;
    public bool ExitingAnchorPoint;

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
        if (((!mouseLaunching.isLaunched || mouseLaunching.onGround) && !anchorPoint.anchorPointActive && !mouseLaunching.draggingLaunch) || doneDoubleJump)
        {
            if (Input.GetKey(KeyCode.A))
            {
                movingLeft = true;
            }
            else if (!Input.GetKeyUp(KeyCode.A))
            {
                movingLeft = false;
            }

            if (Input.GetKey(KeyCode.D))
            {
                movingRight = true;
            }
            else if (!Input.GetKeyUp(KeyCode.D))
            {
                movingRight = false;
            }
        }

        // Jumping
        if (Input.GetKeyDown(KeyCode.Space) && CanJump && !jumping && !returnToGround && !anchorPoint.anchorPointActive)
        {
            jumping_FU = true;

            jumping = true;
            doubleJump = true;
            mouseLaunching.isLaunched = false;
        }
        if (Input.GetKeyDown(KeyCode.Space) && doubleJump && jumping && !anchorPoint.anchorPointActive && !doneDoubleJump && !jumping_FU)
        {
            doubleJump_FU = true;
            jumping = true;
            doneDoubleJump = true;
        }

        // Anchor point Jump/Exit 
        if (anchorPoint.anchorPointActive && Input.GetKeyDown(KeyCode.Space))
        {
            ExitingAnchorPoint = true;

            jumping = true;
            mouseLaunching.isLaunched = false;
            anchorPoint.anchorPointActive = false;
        }

        // Jump Rules
        /*if (!anchorPoint.anchorPointActive && !mouseLaunching.draggingLaunch)
        {
            JumpRules();
        }*/
    }

    void FixedUpdate()
    {
        if (movingLeft)
        {
            playerRb.AddForce(Vector2.left * moveSpeed, ForceMode2D.Impulse);
            movingLeft = false;
            movingRight = false;
        }
        else if (movingRight)
        {
            playerRb.AddForce(Vector2.right * moveSpeed, ForceMode2D.Impulse);
            movingRight = false;
        }
        else if ((!movingLeft && !movingRight && !anchorPoint.anchorPointActive && !mouseLaunching.isLaunched && !mouseLaunching.draggingLaunch) || doneDoubleJump)
        {
            playerRb.linearVelocityX = 0;
        }

        if (jumping_FU)
        {
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumping_FU = false;
        }
        if (doubleJump_FU)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(Vector2.up * (jumpForce + 2), ForceMode2D.Impulse);
            doubleJump_FU = false;
        }

        if (ExitingAnchorPoint)
        {
            playerRb.AddForce(Vector2.up * (jumpForce + 2), ForceMode2D.Impulse);
            ExitingAnchorPoint = false;
        }
        playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -moveSpeed, moveSpeed);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = false;
            returnToGround = false;
            highestPoint = transform.position;
            mouseLaunching.onGround = true;
            doneDoubleJump = false;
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
