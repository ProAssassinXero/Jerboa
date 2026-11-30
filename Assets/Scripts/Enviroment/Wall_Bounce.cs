using UnityEngine;

public class Wall_Bounce : MonoBehaviour
{
    public Movement playerMovement;
    public MouseLaunching mouseLaunching;
    public float bounceLeftForce = 700f;
    public float bounceUpForce = 500f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && mouseLaunching.isLaunched)
        {
            playerMovement.playerRb.AddForce(Vector2.up * 300, ForceMode2D.Force);
            playerMovement.playerRb.AddForce(Vector2.left * 500, ForceMode2D.Force);
        }
    }
}
