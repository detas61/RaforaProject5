using UnityEngine;

public class npcCarControl : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D temas)
    {

            Destroy(temas.gameObject);
    }
}
