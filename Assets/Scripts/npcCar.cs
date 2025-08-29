using UnityEngine;
using UnityEngine.SceneManagement;

public class npcCar : MonoBehaviour
{
    public Sprite[] car_sprites;

    [Header("Hareket ve AI")]
    public float lookAheadDistance = 1.5f;    // Öndeki aracı kontrol edeceğimiz mesafe
    public float accel = 6f;                  // Hedef hıza yükselme hızı (birim/sn^2)
    public float brake = 10f;                 // Hedef hızdan düşme hızı
    public Vector2 moveDirection = Vector2.up; // Arabanın ileri yönü (yukarı)

    private float varsayılan_hız;
    private int gidilen_serit;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Collider2D myCol;

    // Internal
    private float currentSpeed;
    private float minSpeed = 3f; // Minimum hız

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        myCol = GetComponent<Collider2D>();

        if (car_sprites.Length > 0)
        {
            int rastgele_index = Random.Range(0, car_sprites.Length);
            spriteRenderer.sprite = car_sprites[rastgele_index];
        }

        gidilen_serit = Random.Range(1, 5);
        varsayılan_hız = Random.Range(5f, 10f); // Hızı yükselttik
        currentSpeed = varsayılan_hız;

        if (gidilen_serit == 1)
            transform.position = new Vector3(-1.45f, transform.position.y + 10, 0);
        else if (gidilen_serit == 2)
            transform.position = new Vector3(-0.5f, transform.position.y + 10, 0);
        else if (gidilen_serit == 3)
            transform.position = new Vector3(0.5f, transform.position.y + 10, 0);
        else if (gidilen_serit == 4)
            transform.position = new Vector3(1.45f, transform.position.y + 10, 0);
    }

    private void FixedUpdate()
    {
        Vector2 dir = moveDirection.normalized;

        // Ray başlangıcını öne kaydır (collider'a çarpmamak için)
        float frontOffset = 0.05f;
        if (myCol != null)
            frontOffset += Mathf.Max(myCol.bounds.extents.x, myCol.bounds.extents.y);
        Vector2 origin = (Vector2)transform.position + dir * frontOffset;

        // Raycast ile öndeki arabayı kontrol et
        RaycastHit2D hit = Physics2D.Raycast(origin, dir, lookAheadDistance);

        // Hedef hız varsayılan olarak
        float targetSpeed = varsayılan_hız;

        if (hit.collider != null && hit.collider.gameObject != gameObject)
        {
            Rigidbody2D frontRb = hit.rigidbody ?? hit.collider.attachedRigidbody;
            if (frontRb != null)
            {
                // Ön aracın hızını al ve minimum hız uygula
                targetSpeed = Mathf.Max(minSpeed, Mathf.Abs(frontRb.linearVelocity.magnitude));
            }
            else
            {
                targetSpeed = minSpeed; // Rigidbody yoksa minimum hızla devam
            }
        }

        // Hızı yumuşak şekilde hedefe yaklaştır
        float rate = (targetSpeed < currentSpeed) ? brake : accel;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);

        // Rigidbody'ye uygula
        rb.linearVelocity = dir * currentSpeed;
    }

    private void OnCollisionEnter2D(Collision2D temas)
    {
        if (temas.gameObject.tag == "mainCar")
        {
            SceneManager.LoadScene("mainMenu");
        }
    }

    private void OnTriggerEnter2D(Collider2D temas)
    {
        if (temas.gameObject.tag == "sollama")
        {
            scoreManager.score += 25;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 dir = moveDirection.normalized;
        float frontOffset = 0.05f;
        if (myCol != null)
            frontOffset += Mathf.Max(myCol.bounds.extents.x, myCol.bounds.extents.y);
        Vector2 origin = (Vector2)transform.position + dir * frontOffset;
        Gizmos.DrawLine(origin, origin + dir * lookAheadDistance);
    }
}
