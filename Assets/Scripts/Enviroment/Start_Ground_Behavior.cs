using UnityEngine;

public class Start_Ground_Behavior : MonoBehaviour
{
    public Movement playerMovement;

    private void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.GetComponent<BoxCollider2D>().isTrigger = false;
            gameObject.tag = "Ground";
            playerMovement.levelStarted = true;
        }
    }
}
