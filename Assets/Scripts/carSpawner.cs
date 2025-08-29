using System.Collections;
using UnityEngine;

public class carSpawner : MonoBehaviour
{
    public GameObject random_car_npc;
    bool car_spawn = true;
    void Start()
    {
        StartCoroutine(bekle());
    }

    public IEnumerator bekle()
    {
        while (car_spawn == true) 
        {
            Instantiate(random_car_npc, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(1.4f, 2f));
        }
        
    }
}
