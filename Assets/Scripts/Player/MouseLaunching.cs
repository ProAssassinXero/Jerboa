using Unity.VisualScripting;
using UnityEngine;

public class MouseLaunching : MonoBehaviour
{
    public Vector2 launchDirection;
    public Vector2 mousePosition;
    public Rigidbody2D rigidbody2D;
    public SpriteRenderer spriteRenderer;
    public float launchForce = 500f;
    public float dragDistance;
    public bool isLaunched;

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {
    }

    void OnMouseDown()
    {
        spriteRenderer.color = Color.red;
    }

    void OnMouseUp()
    {
        launchDirection = launchDirection - (Vector2)transform.position;
        launchDirection.Normalize();
        isLaunched = true;

        rigidbody2D.AddForce(-launchDirection * launchForce);
        spriteRenderer.color = Color.white;
        rigidbody2D.linearVelocity = Vector2.zero;
    }

    void OnMouseDrag()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        launchDirection = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isLaunched = false;
        }
    }
}
