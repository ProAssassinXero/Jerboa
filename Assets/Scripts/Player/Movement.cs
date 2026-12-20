using System.Collections;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public bool levelStarted;

    public MouseLaunching mouseLaunching;
    public Anchor_Point_Manager anchorPoint;
    public Anchor_Point2 anchorPointScript;
    public Rigidbody2D playerRb;
    public bool jumping;
    public bool returnToGround;
    public Vector2 highestPoint;
    public bool CanJump = true;
    public bool doubleJump;
    public bool doneDoubleJump;
    public bool timedJump;

    public float xVelocityClamp;
    public float moveSpeed = 10f;
    public float jumpImpulse = 50f;
    public float jumpForce = 8f;
    public float trueJumpForce = 30f;
    public float trueJumpTime = 0.2f;
    public float releaseJumpForce = -10f;
    public float fallForce = -500f;
    public float fallForceTime = 0.8f;

    [Header("Player Parts")]

    public bool movingLeft;
    public bool movingRight;
    public bool jumping_FU;
    public bool doubleJump_FU;
    public bool jumpLaunchCancel;
    public bool ExitingAnchorPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        mouseLaunching = GetComponent<MouseLaunching>();
        anchorPoint = GetComponent<Anchor_Point_Manager>();

        // start the level with player lauched up for a dynamic start
        playerRb.AddForce(Vector2.up * (jumpForce + 5), ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        // Jumping Velocity Clamp
        if (jumping && !mouseLaunching.isLaunched)
        {
            playerRb.linearVelocityY = Mathf.Clamp(playerRb.linearVelocityY, -Mathf.Infinity, 13);
        }

        // If the anchor point script is null, return to avoid errors
        if (anchorPoint.anchor_Point2 == null)
        {
            return;
        }
        // If the anchor point script is not null, assign it to the anchorPointScript variable
        else if (anchorPoint.anchor_Point2 != null)
        {
            anchorPointScript = anchorPoint.anchor_Point2;

            // Movement
            if (((!mouseLaunching.isLaunched || mouseLaunching.onGround) && !anchorPointScript.anchorPointActive && !mouseLaunching.draggingLaunch && levelStarted) || doneDoubleJump)
            {
                if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
                {
                    movingLeft = false;
                    movingRight = false;
                }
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
            if (Input.GetKeyDown(KeyCode.Space) && CanJump && !jumping && !returnToGround && !anchorPointScript.anchorPointActive && levelStarted)
            {
                jumping_FU = true;

                jumping = true;
                doubleJump = true;
                mouseLaunching.isLaunched = false;
            }
            // Double Jumping
            if (Input.GetKeyDown(KeyCode.Space) && doubleJump && jumping && !anchorPointScript.anchorPointActive && !doneDoubleJump && !jumping_FU && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched)
            {
                jumping = true;
                doubleJump_FU = true;
                doneDoubleJump = true;
                returnToGround = false;
                mouseLaunching.isLaunched = false;
            }

            // Mouse Launching Jump-Cancel
            if (Input.GetKeyDown(KeyCode.Space) && mouseLaunching.isLaunched && !anchorPointScript.anchorPointActive && !jumpLaunchCancel)
            {
                mouseLaunching.draggingLaunch = false;
                mouseLaunching.isLaunched = false;
                jumpLaunchCancel = true;
                returnToGround = false;
            }

            // Anchor Point jump disable (Bug Suppression)
            if (Input.GetMouseButton(0) && (anchorPointScript.anchorPointActive || mouseLaunching.draggingLaunch || mouseLaunching.isLaunched))
            {
                jumping = false;
                doubleJump = false;
                doneDoubleJump = false;

                jumping_FU = false;
                doubleJump_FU = false;
                jumpLaunchCancel = false;
            }

            //Anchor point Jump/Exit 
            if (anchorPointScript.anchorPointActive && Input.GetKeyDown(KeyCode.Space))
            {
                ExitingAnchorPoint = true;
                jumping = true;
                doubleJump = true;
                mouseLaunching.isLaunched = false;
                anchorPointScript.anchorPointActive = false;
            }

            // Jump Rules
            if (!anchorPointScript.anchorPointActive && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched && ((jumping && doneDoubleJump) || jumping || jumpLaunchCancel))
            {
                JumpRules();
            }
        }
    }

    void FixedUpdate()
    {
        if (anchorPoint.anchor_Point2 == null)
        {
            return;
        }
        else
        {
            anchorPointScript = anchorPoint.anchor_Point2;

            // Movement
            if (movingLeft && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched)
            {
                playerRb.AddForce(Vector2.left * moveSpeed, ForceMode2D.Impulse);
                movingLeft = false;
                movingRight = false;
                playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -xVelocityClamp, xVelocityClamp);
            }
            else if (movingRight && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched)
            {
                playerRb.AddForce(Vector2.right * moveSpeed, ForceMode2D.Impulse);
                movingRight = false;
                playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -xVelocityClamp, xVelocityClamp);
            }
            else if ((!movingLeft && !movingRight && !anchorPointScript.anchorPointActive && !mouseLaunching.isLaunched && !mouseLaunching.draggingLaunch) || doneDoubleJump)
            {
                playerRb.linearVelocityX = 0;
            }

            // Jumping
            if (jumping_FU)
            {
                timedJump = true;
                StartCoroutine(JumpTime());
            }

            if (timedJump)
            {
                playerRb.linearVelocityY = trueJumpForce;
                jumping_FU = false;
            }
            // Double Jumping
            if (doubleJump_FU)
            {
                playerRb.linearVelocityY = jumpImpulse;
                doubleJump_FU = false;
            }

            // Jump Launch Canceling
            if (jumpLaunchCancel)
            {
                playerRb.linearVelocityY = 8;
                jumpLaunchCancel = false;
            }
            // Anchor Point Jumping
            if (ExitingAnchorPoint)
            {
                playerRb.AddForce(Vector2.up * (jumpForce + 2), ForceMode2D.Impulse);
                ExitingAnchorPoint = false;
            }
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        // Reset jumping and returnToGround when the player collides with the ground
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
        // Set jumping and returnToGround when the player leaves the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = true;
            returnToGround = false;
        }
    }
    public void OnCollisionStay2D(Collision2D collision)
    {
        // Reset jumping and returnToGround when the player is on the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = false;
            returnToGround = false;
        }
    }

    public void JumpRules()
    {
        if (!mouseLaunching.isLaunched && !mouseLaunching.draggingLaunch)
        {
            // If the player releases the jump button, set the velocity to a small negative value
            if (Input.GetKeyUp(KeyCode.Space) && !returnToGround)
            {
                playerRb.linearVelocityY = releaseJumpForce;
                returnToGround = true;
                timedJump = false;
            }
        }
    }

    public IEnumerator JumpTime()
    {
        yield return new WaitForSeconds(trueJumpTime);
        timedJump = false;
        playerRb.linearVelocityY = releaseJumpForce;
    }
}
