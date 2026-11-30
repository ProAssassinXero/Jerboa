using UnityEngine;

public class Ability_1_Enabler : MonoBehaviour
{
    public Ability_1 playerAbility_1;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerAbility_1.touchingAbility_1 = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            playerAbility_1.touchingAbility_1 = false;
        }
    }
}
