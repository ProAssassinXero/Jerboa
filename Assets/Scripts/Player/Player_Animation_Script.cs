using System.Collections;
using UnityEngine;

public class Animation_Script : MonoBehaviour
{
    public Movement playerMovement;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Vector2 velocity;
    public bool isLaunching;

    public float lastXVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<Movement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator.SetBool("Jump_Cont", true);
        lastXVelocity = 1;
    }

    // Update is called once per frame
    void Update()
    {
        velocity = playerMovement.playerRb.linearVelocity;

        if (playerMovement.playerRb.linearVelocityX != 0)
        {
            lastXVelocity = playerMovement.playerRb.linearVelocityX;
        }

        // Flip the sprite based on the last X velocity
        if (lastXVelocity < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (lastXVelocity > 0)
        {
            spriteRenderer.flipX = false;
        }

        Idle();
        Walking();
        Jumping();
        Squidge();

        // Mouse Launching Animation
        if (playerMovement.mouseLaunching.draggingLaunch && !isLaunching)
        {
            MouseLaunchHold();
        }
        if (Input.GetMouseButtonUp(0) && isLaunching)
        {
            StartCoroutine(GroundCheck());
            animator.SetBool("MouseLaunchHoldEnd", true);
            isLaunching = false;
        }
    }

    public void Idle()
    {
        // Idle Animation_____________________________________________________
        Vector2 playerRb = playerMovement.playerRb.linearVelocity;
        // Idle
        if (playerRb.x == 0 && playerRb.y == 0 && lastXVelocity != 0 && !animator.GetBool("isWalk") && !animator.GetBool("isJump") && !playerMovement.jumping && !animator.GetBool("Squidge"))
        {
            animator.SetBool("isIdle", true);
        }
        else
        {
            animator.SetBool("isIdle", false);
        }
    }
    // Walking Animation____________________________________________________
    public void Walking()
    {
        //limits
        if (playerMovement.playerRb.linearVelocity.y >= 1 && playerMovement.playerRb.linearVelocity.y <= 1)
        {
            animator.SetBool("Jump_Cont", true);
            animator.SetBool("isWalk", false);
        }
        if (animator.GetBool("isJump"))
        {
            animator.SetBool("Jump_Cont", true);
            animator.SetBool("isWalk", false);
        }
        if (animator.GetBool("MouseLaunchHold"))
        {
            animator.SetBool("MouseLaunchHold", true);
            animator.SetBool("isWalk", false);
        }

        // Walking Animation
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) && playerMovement.playerRb.linearVelocity.y == 0 && !animator.GetBool("isJump") && !animator.GetBool("Jump_Cont") && playerMovement.playerRb.linearVelocityY == 0)
        {
            animator.SetBool("isWalk", true);
        }
        else
        {
            animator.SetBool("isWalk", false);
        }
    }

    //Jump______________________________________________________
    // Jumping Animation
    public void Jumping()
    {
        if (playerMovement.jumping)
        {
            animator.SetBool("isJump", true);
        }
    }

    // Continue Jumping Animation
    public void ContinueJumpAnim()
    {
        if (playerMovement.playerRb.linearVelocity.y != 0)
        {
            animator.SetBool("isWalk", false);
            animator.SetBool("Jump_Cont", true);
            StartCoroutine(GroundCheck());
        }
    }
    // End Jumping Animation
    public void EndJumpLand()
    {
        animator.SetBool("JumpLand", false);
    }

    // Squidge Animation_______________________________________

    public void Squidge()
    {
        if (Input.GetKey(KeyCode.S) && !animator.GetBool("isWalk") && !animator.GetBool("isJump"))
        {
            animator.SetBool("Squidge", true);
        }
        else if (Input.GetKeyUp(KeyCode.S))
        {
            animator.SetBool("Squidge", false);
        }
    }
    // Mouse launch hold animation____________________________

    public void MouseLaunchHold()
    {
        if (Input.GetMouseButton(0))
        {
            animator.SetBool("MouseLaunchHold", true);
            isLaunching = true;
        }
    }

    // Collision Detection____________________________________________________
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            animator.SetBool("MouseLaunchHoldEnd", false);
            animator.SetBool("MouseLaunchHold", false);

            animator.SetBool("isJump", false);
            animator.SetBool("Jump_Cont", false);
            animator.SetBool("JumpLand", true);
            Debug.Log("Landed");
        }
    }

    // Coroutine to check if the player is on the ground after releasing the mouse button
    public IEnumerator GroundCheck()
    {
        yield return new WaitForSeconds(0.1f);
        if (playerMovement.playerRb.linearVelocity.y == 0)
        {
            animator.SetBool("MouseLaunchHold", false);
            animator.SetBool("Jump_Cont", false);
            animator.SetBool("JumpLand", true);
        }
        else
        {
            animator.SetBool("MouseLaunchHoldEnd", true);
        }
    }
}
