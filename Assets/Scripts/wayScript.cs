using UnityEngine;

public class wayScript : MonoBehaviour
{
    public GameObject way;
    bool spawn = false;
    private void OnTriggerEnter2D(Collider2D temas)
    {
        if (temas.gameObject.tag == "mainCar" && spawn == false) 
        {
            Vector3 spawn_location = new Vector3(transform.position.x, transform.position.y + 10, 0);
            Instantiate(way, spawn_location, Quaternion.identity);
            scoreManager.score += 10;
            spawn = true;  
        }
        if(temas.gameObject.tag == "control")
        {
            Destroy(gameObject);
        }
    }
    
}
