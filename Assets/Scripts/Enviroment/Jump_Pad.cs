using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Jump_Pad : MonoBehaviour
{
    public Movement playerMovement;
    public Vector2 playerVelocity;
    public float jumpForce = 1;
    public bool touch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!touch)
        {
            playerVelocity = playerMovement.playerRb.linearVelocity;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerMovement.jumping = true;
            playerMovement.playerRb.AddForce(Vector2.up * (jumpForce + Mathf.Abs(playerVelocity.y) - 3f), ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        touch = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        touch = false;
    }

}
