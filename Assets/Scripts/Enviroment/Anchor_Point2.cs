using UnityEngine;

public class Anchor_Point2 : MonoBehaviour
{
    public MouseLaunching mouseLauncher;
    public bool anchorPointActive;
    public bool leftTheAnchorPoint;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        mouseLauncher = player.GetComponent<MouseLaunching>();
    }

    // Update is called once per frame
    void Update()
    {
        if (anchorPointActive && Input.GetMouseButton(0) && !leftTheAnchorPoint)
        {
            player.transform.position = transform.position;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        if (anchorPointActive && Input.GetMouseButtonUp(0))
        {
            leftTheAnchorPoint = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anchorPointActive = true;
            leftTheAnchorPoint = false;
            mouseLauncher.isLaunched = true;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        mouseLauncher.isLaunched = false;
    }

    /*private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anchorPointActive = true;
            mouseLauncher.isLaunched = true;
        }
    }*/

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anchorPointActive = false;
        }
    }
}
