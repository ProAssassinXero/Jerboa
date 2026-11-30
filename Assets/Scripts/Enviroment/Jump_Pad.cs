using UnityEngine;

public class Jump_Pad : MonoBehaviour
{
    public Movement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerMovement.jumping = true;
            playerMovement.playerRb.AddForce(Vector2.up * 16, ForceMode2D.Impulse);
        }
    }
}
