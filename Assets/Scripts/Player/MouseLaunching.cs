using UnityEngine;

public class MouseLaunching : MonoBehaviour
{
    public Anchor_Point2 anchorPointScript;
    public Vector2 launchDirection;
    public Vector2 mousePosition;
    public Rigidbody2D rigidbody2D;
    public SpriteRenderer spriteRenderer;
    public float launchForce = 500f;
    public float dragDistance;
    public bool isLaunched;
    public bool draggingLaunch;
    public bool onGround;

    public bool instalaunch;

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMouseDown()
    {
        spriteRenderer.color = Color.red;
    }

    void OnMouseUp()
    {
        if (!isLaunched && onGround)
        {
            launchDirection = launchDirection - (Vector2)transform.position;
            launchDirection.Normalize();

            rigidbody2D.AddForce(-launchDirection * launchForce);
            spriteRenderer.color = Color.white;
            rigidbody2D.linearVelocity = Vector2.zero;
            isLaunched = true;
        }

        if (anchorPointScript.anchorPointActive && isLaunched)
        {
            anchorPointScript.anchorPointActive = false;
            launchDirection = launchDirection - (Vector2)transform.position;
            launchDirection.Normalize();

            rigidbody2D.AddForce(-launchDirection * launchForce);
            spriteRenderer.color = Color.white;
            rigidbody2D.linearVelocity = Vector2.zero;
        }
        draggingLaunch = false;
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            launchDirection = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
            draggingLaunch = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (!isLaunched && onGround)
            {
                launchDirection = launchDirection - (Vector2)transform.position;
                launchDirection.Normalize();

                rigidbody2D.AddForce(-launchDirection * launchForce);
                spriteRenderer.color = Color.white;
                rigidbody2D.linearVelocity = Vector2.zero;
                isLaunched = true;
            }

            if (anchorPointScript.anchorPointActive && isLaunched)
            {
                anchorPointScript.anchorPointActive = false;
                launchDirection = launchDirection - (Vector2)transform.position;
                launchDirection.Normalize();

                rigidbody2D.AddForce(-launchDirection * launchForce);
                spriteRenderer.color = Color.white;
                rigidbody2D.linearVelocity = Vector2.zero;
            }
            draggingLaunch = false;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isLaunched = false;
            onGround = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
}
