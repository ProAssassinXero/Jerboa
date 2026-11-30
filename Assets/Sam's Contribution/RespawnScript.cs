using UnityEngine;
using System.Collections;

public class RespawnScript : MonoBehaviour
{
    public Transform RespawnPoint;
    public Rigidbody2D rigidbody2D;

    public DecayScript decayScript;
    public Player_Movemnet player_Movemnet;

    public float RespawnDelay = 3f;

    private bool IsRespawning = false;

    private void Awake()
    {
        Time.timeScale = 1f;
        Restart();
    }

    public void Restart()
{
    if (IsRespawning)
        return;

    IsRespawning = true;

    player_Movemnet.ResetMovementState();

    // Stop physics
    rigidbody2D.linearVelocity = Vector2.zero;
    rigidbody2D.angularVelocity = 0f;

    rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
    rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

    // Move to the spawn position
    rigidbody2D.position = RespawnPoint.position;
    transform.position = RespawnPoint.position;

    // Reset decay
    decayScript.Reset();

    StartCoroutine(Release(RespawnDelay));
}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Death"))
        {
            Restart();
        }
    }

    private IEnumerator Release(float delay)
{
    yield return new WaitForSeconds(delay);

    // Restore normal physics
    rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
    rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;

    rigidbody2D.linearVelocity = Vector2.zero;
    rigidbody2D.angularVelocity = 0f;

    // Reset movement state
    player_Movemnet.ResetMovementState();

    // Refresh physics contacts
    Physics2D.SyncTransforms();

    // Restart decay
    decayScript.Decaystart();

    IsRespawning = false;
}
}