using UnityEngine;

public class Collider_Controller : MonoBehaviour
{
    public bool colliderChTriggered;
    public MouseLaunching mouseLaunching;
    public Movement playerMovement;

    [Header("BoxCollider")]
    public BoxCollider2D playerBoxCollider;
    public Vector2 playerBoxScale_Start;
    public Vector2 playerBoxOffset_Start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseLaunching = GetComponent<MouseLaunching>();
        playerMovement = GetComponent<Movement>();

        // Box Collider 2D
        playerBoxCollider = GetComponent<BoxCollider2D>();
        playerBoxScale_Start = playerBoxCollider.size;
        playerBoxOffset_Start = playerBoxCollider.offset;
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseLaunching.isLaunched && !colliderChTriggered)
        {
            colliderChTriggered = true;
            playerBoxCollider.size = new Vector2(1f, 1f);
            playerBoxCollider.offset = new Vector2(-0.04f, -0.4f);
        }
        if (playerMovement.playerRb.linearVelocityY > 0 && !colliderChTriggered)
        {
            colliderChTriggered = true;
            playerBoxCollider.size = new Vector2(1f, 1f);
            playerBoxCollider.offset = new Vector2(-0.04f, -0.4f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            playerBoxCollider.size = playerBoxScale_Start;
            playerBoxCollider.offset = playerBoxOffset_Start;
            colliderChTriggered = false;
        }
    }
}
