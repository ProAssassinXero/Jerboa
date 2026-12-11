using UnityEngine;

public class Anchor_Point_Manager : MonoBehaviour
{
    public Anchor_Point2 anchor_Point2;

    private void Start()
    {
        anchor_Point2 = GameObject.FindGameObjectWithTag("AnchorPoint").GetComponent<Anchor_Point2>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("AnchorPoint"))
        {
            // Get the Anchor_Point2 component from the anchor point object
            anchor_Point2 = other.gameObject.GetComponent<Anchor_Point2>();
        }
    }
}
