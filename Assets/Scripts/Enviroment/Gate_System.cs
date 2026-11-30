using UnityEngine;

public class Gate_System : MonoBehaviour
{
    public GameObject gate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GetComponent<SpriteRenderer>().color = new Color(0, 255, 0);
            gate.SetActive(false);
        }
    }
}
