using UnityEngine;
using UnityEngine.SceneManagement;

public class npcCar : MonoBehaviour
{
    public Sprite[] car_sprites;

    private float varsayýlan_hýz;
    private int gidilen_serit;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (car_sprites.Length > 0)
        {
            int rastgele_index = Random.Range(0, car_sprites.Length);
            spriteRenderer.sprite = car_sprites[rastgele_index];
        }

        gidilen_serit = Random.Range(1,5);
        varsayýlan_hýz = Random.Range(2f , 4f);

        if(gidilen_serit == 1)
        {
            transform.position = new Vector3(-1.45f, transform.position.y + 10, 0);
        }
        else if(gidilen_serit == 2)
        {
            transform.position = new Vector3(-0.5f, transform.position.y + 10, 0);
        }
        else if(gidilen_serit == 3)
        {
            transform.position = new Vector3(0.5f, transform.position.y + 10, 0);
        }
        else if(gidilen_serit == 4)
        {
            transform.position = new Vector3(1.45f, transform.position.y + 10, 0);
        }

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, varsayýlan_hýz * 50 * Time.deltaTime);
    }
    private void OnCollisionEnter2D(Collision2D temas)
    {
        if(temas.gameObject.tag == "mainCar")
        {
            SceneManager.LoadScene("mainMenu");
        }
    }
    private void OnTriggerEnter2D(Collider2D temas)
    {
        if(temas.gameObject.tag == "sollama")
        {
            scoreManager.score+=25;
        }
    }
}
