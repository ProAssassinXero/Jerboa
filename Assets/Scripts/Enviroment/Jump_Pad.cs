using UnityEngine;

public class Jump_Pad : MonoBehaviour
{
    public Movement playerMovement;
    public Vector2 playerVelocity;
    public float jumpForce;
    public bool touch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!touch)
        {
            playerVelocity = playerMovement.playerRb.linearVelocity;
        }
        if (touch)
        {
            playerMovement.jumping = true;
            playerMovement.playerRb.linearVelocityY = 0;

            if (playerMovement.playerRb.linearVelocityY == 0 && touch)
            {
                playerMovement.playerRb.linearVelocityY = jumpForce;
            }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touch = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touch = false;
        }
    }

}
