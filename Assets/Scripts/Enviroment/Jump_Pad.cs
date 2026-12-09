using UnityEngine;

public class Jump_Pad : MonoBehaviour
{
    public Movement playerMovement;
    public Vector2 playerVelocity;
    public float jumpForce = 1;
    public float jumpForce_Clamp;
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
            jumpForce_Clamp = Mathf.Clamp(playerVelocity.y, 10, 20);
            playerMovement.playerRb.AddForce(Vector2.up * jumpForce_Clamp, ForceMode2D.Impulse);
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
