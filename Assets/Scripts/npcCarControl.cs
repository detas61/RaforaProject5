using UnityEngine;

public class npcCarControl : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D temas)
    {
        if(temas.gameObject.tag == "npcCar")
        {
            Destroy(gameObject);
        }
    }
}
