using UnityEngine;

public class Movement : MonoBehaviour
{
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

    public float moveSpeed = 10f;
    public float jumpForce = 8f;
    public float releaseJumpForce = -2f;
    public float fallForce = -300f;
    public float fallForceTime = 0.5f;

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
    }

    // Update is called once per frame
    void Update()
    {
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
            if (((!mouseLaunching.isLaunched || mouseLaunching.onGround) && !anchorPointScript.anchorPointActive && !mouseLaunching.draggingLaunch) || doneDoubleJump)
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
            if (Input.GetKeyDown(KeyCode.Space) && CanJump && !jumping && !returnToGround && !anchorPointScript.anchorPointActive)
            {
                jumping_FU = true;

                jumping = true;
                doubleJump = true;
                mouseLaunching.isLaunched = false;
            }
            // Double Jumping
            if (Input.GetKeyDown(KeyCode.Space) && doubleJump && jumping && !anchorPointScript.anchorPointActive && !doneDoubleJump && !jumping_FU && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched)
            {
                doubleJump_FU = true;
                jumping = true;
                doneDoubleJump = true;
                mouseLaunching.isLaunched = false;
            }

            // Mouse Launching Jump-Cancel
            if (Input.GetKeyDown(KeyCode.Space) && mouseLaunching.isLaunched && !anchorPointScript.anchorPointActive && !jumpLaunchCancel)
            {
                mouseLaunching.draggingLaunch = false;
                mouseLaunching.isLaunched = false;
                jumpLaunchCancel = true;
            }

            // Anchor Point Jump Rule
            if (Input.GetMouseButtonDown(0) && anchorPointScript.anchorPointActive)
            {
                jumping = false;
                doubleJump = false;
                doneDoubleJump = false;
                mouseLaunching.isLaunched = true;
            }

            //Anchor point Jump/Exit 
            if (anchorPointScript.anchorPointActive && Input.GetKeyDown(KeyCode.Space))
            {
                ExitingAnchorPoint = true;

                jumping = true;
                mouseLaunching.isLaunched = false;
                anchorPointScript.anchorPointActive = false;
            }

            // Jump Rules
            if (!anchorPointScript.anchorPointActive && !mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched && (jumping || doneDoubleJump))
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
            if (movingLeft)
            {
                playerRb.AddForce(Vector2.left * moveSpeed, ForceMode2D.Impulse);
                movingLeft = false;
                movingRight = false;
                playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -moveSpeed, moveSpeed);
            }
            else if (movingRight)
            {
                playerRb.AddForce(Vector2.right * moveSpeed, ForceMode2D.Impulse);
                movingRight = false;
                playerRb.linearVelocityX = Mathf.Clamp(playerRb.linearVelocityX, -moveSpeed, moveSpeed);
            }
            else if ((!movingLeft && !movingRight && !anchorPointScript.anchorPointActive && !mouseLaunching.isLaunched && !mouseLaunching.draggingLaunch) || doneDoubleJump)
            {
                playerRb.linearVelocityX = 0;
            }

            // Jumping
            if (jumping_FU)
            {
                playerRb.linearVelocityY = jumpForce;
                jumping_FU = false;
            }
            // Double Jumping
            if (doubleJump_FU)
            {
                playerRb.linearVelocity = Vector2.zero;
                playerRb.AddForce(Vector2.up * (jumpForce + 2), ForceMode2D.Impulse);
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
        // If the player releases the jump button, set the velocity to a small negative value
        if (Input.GetKeyUp(KeyCode.Space) && !returnToGround)
        {
            playerRb.linearVelocityY = releaseJumpForce;
            returnToGround = true;
        }
        // If the player is falling and hasn't reached the ground yet, apply a downward force to make the fall faster
        if (playerRb.linearVelocityY < 0 && !returnToGround)
        {
            playerRb.linearVelocityY = 0;
            playerRb.linearVelocityY = Mathf.Lerp(playerRb.linearVelocityY, fallForce, Time.deltaTime * fallForceTime);
            returnToGround = true;
            Debug.Log("Falling");
        }
    }
}
