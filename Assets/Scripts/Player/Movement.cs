using UnityEngine;

public class Movement : MonoBehaviour
{
    public MouseLaunching mouseLaunching;
    public Rigidbody2D playerRb;
    public bool jumping;
    public bool jumpMomentum;
    public float jumpHoldTime;
    public Vector2 highestPoint;
    public bool CanJump = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        mouseLaunching = GetComponent<MouseLaunching>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!mouseLaunching.isLaunched)
        {
            if (Input.GetKey(KeyCode.A))
            {
                playerRb.transform.Translate(Vector2.left * Time.deltaTime * 10);
            }
            if (Input.GetKey(KeyCode.D))
            {
                playerRb.transform.Translate(Vector2.right * Time.deltaTime * 10);
            }
        }

        if (Input.GetKey(KeyCode.Space) && CanJump)
        {
            if (!jumping)
            {
                playerRb.AddForce(Vector2.up * 8, ForceMode2D.Impulse);
                jumping = true;
                jumpMomentum = true;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            playerRb.linearVelocityY = -0.5f;
        }

        JumpRules();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumping = false;
            jumpHoldTime = 0;
            highestPoint = transform.position;
        }
    }

    public void JumpHoldTime()
    {
        playerRb.linearVelocityY = 5;
        jumpMomentum = false;
    }

    public void JumpRules()
    {
        if (jumping && playerRb.linearVelocityY > 0)
        {
            highestPoint = transform.position;
        }
        if (transform.position.y < highestPoint.y)
        {
            playerRb.linearVelocityY = 0f;
            playerRb.linearVelocityY = -10f;
        }
    }
}
