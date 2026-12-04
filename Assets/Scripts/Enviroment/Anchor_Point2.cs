using UnityEngine;

public class Anchor_Point2 : MonoBehaviour
{
    public MouseLaunching mouseLauncher;
    public bool pressedE;
    public bool anchorPointActive;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            pressedE = true;
        }

        if (anchorPointActive && pressedE)
        {
            player.transform.position = transform.position;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anchorPointActive = true;
            mouseLauncher.isLaunched = true;
            pressedE = false;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anchorPointActive = false;
            pressedE = false;
        }
    }
}
