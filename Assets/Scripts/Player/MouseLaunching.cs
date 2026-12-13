using System.Collections;
using UnityEngine;

public class MouseLaunching : MonoBehaviour
{
    public Anchor_Point_Manager anchorPointManagerScript;
    public Anchor_Point2 anchorPointScript;
    public Vector2 launchDirection;
    public Vector2 mousePosition;
    public Rigidbody2D rigidbody2D;
    public SpriteRenderer spriteRenderer;
    public float launchForce = 1500f;
    public float dragDistance;
    public bool isLaunched;
    public bool draggingLaunch;
    public bool onGround;

    public bool instalaunch;

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anchorPointManagerScript = GetComponent<Anchor_Point_Manager>();
    }

    void OnMouseDown()
    {
    }

    void Update()
    {
        if (anchorPointManagerScript.anchor_Point2 == null)
        {
            return;
        }
        else
        {
            anchorPointScript = anchorPointManagerScript.anchor_Point2;
        }

        if (Input.GetMouseButton(0) || (Input.GetMouseButton(0) && anchorPointScript.leftTheAnchorPoint))
        {
            mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            launchDirection = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
            if (onGround)
            {
                draggingLaunch = true;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if ((!isLaunched && onGround) || (isLaunched && anchorPointScript.anchorPointActive))
            {
                // Calculate the launch direction and normalize it
                launchDirection = launchDirection - (Vector2)transform.position;
                launchDirection.Normalize();

                // Apply force in the opposite direction of the launchDirection
                rigidbody2D.AddForce(-launchDirection * launchForce);
                isLaunched = true;

                // Detect if player is still on the ground and reset isLaunched after a short delay
                StartCoroutine(LaunchCoroutine());
            }
            // Set draggingLaunch to false after launching
            draggingLaunch = false;
        }

        // Reset isLaunched if the player is on the ground and has finished jumping
        if ((onGround && isLaunched && GetComponent<Movement>().jumping_FU))
        {
            isLaunched = false;
        }
    }

    // Coroutine to reset isLaunched after a short delay
    public IEnumerator LaunchCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        if (isLaunched && onGround)
        {
            isLaunched = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Reset isLaunched when the player collides with the ground or a jump pad
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Jumppad"))
        {
            isLaunched = false;
            onGround = true;
            anchorPointScript.leftTheAnchorPoint = true;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Reset isLaunched when the player collides with the ground or a jump pad
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Jumppad"))
        {
            onGround = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Set onGround to false when the player leaves the ground or a jump pad
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Jumppad"))
        {
            onGround = false;
            draggingLaunch = false;
        }
    }
}
