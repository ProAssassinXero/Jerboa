using UnityEngine;

public class Anchor_Point : MonoBehaviour
{
    public bool isAnchorPointActive;
    public float DistanceToAnchorPoint;
    public Vector2 playerDirectionFromAnchorPoint;
    public float playerSpeedLimit = 10f;
    public float distanceThreshold = 3f;
    public float force = 10f;
    public float originalGravityScale;
    public float playerGravityScaleWithAnchorPoint;
    public GameObject player;
    public Rigidbody2D playerRb;
    public Vector2 playerVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerRb = player.GetComponent<Rigidbody2D>();
        originalGravityScale = playerRb.gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (isAnchorPointActive)
        {
            playerRb.gravityScale = playerGravityScaleWithAnchorPoint;
            // Calculate the distance and direction from the player to the anchor point
            DistanceToAnchorPoint = Vector2.Distance(transform.position, player.transform.position);
            playerDirectionFromAnchorPoint = (player.transform.position - transform.position).normalized;


            // Check if the player is to the left or right of the anchor point and apply force accordingly
            if (playerDirectionFromAnchorPoint.x < 0 && player.transform.position.x < transform.position.x - distanceThreshold)
            {
                playerRb.AddForce(Vector2.right * force, ForceMode2D.Impulse);
            }
            else if (playerDirectionFromAnchorPoint.x > 0 && player.transform.position.x > transform.position.x + distanceThreshold)
            {
                playerRb.AddForce(Vector2.left * force, ForceMode2D.Impulse);
            }

            // Check if the player is above or below the anchor point and apply force accordingly
            if (playerDirectionFromAnchorPoint.y < 0 && player.transform.position.y < transform.position.y - distanceThreshold)
            {
                playerRb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            }
            else if (playerDirectionFromAnchorPoint.y > 0 && player.transform.position.y > transform.position.y + distanceThreshold)
            {
                playerRb.AddForce(Vector2.down * 0.1f, ForceMode2D.Impulse);
            }
        }
        else
        {
            playerRb.gravityScale = originalGravityScale;
        }

        playerVelocity = playerRb.linearVelocity;
        playerVelocity.x = Mathf.Clamp(playerVelocity.x, -playerSpeedLimit, playerSpeedLimit);
        playerVelocity.y = Mathf.Clamp(playerVelocity.y, -playerSpeedLimit, playerSpeedLimit);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isAnchorPointActive = true;
        }
    }
}
