using UnityEngine;

public class mainCar : MonoBehaviour
{
    public float dikey_hýz,yatay_hýz, varsayýlan_hýz;
    private float dikey_hareket,yatay_hareket;
    Rigidbody2D rb;

    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        dikey_hareket = Input.GetAxis("Vertical");
        yatay_hareket = Input.GetAxis("Horizontal");

        float toplam_dikey_hýz = (varsayýlan_hýz + dikey_hareket * dikey_hýz) * 50 * Time.deltaTime;
        float toplam_yatay_hýz = yatay_hareket * yatay_hýz * 100 * Time.deltaTime;

        rb.linearVelocity = new Vector3(toplam_yatay_hýz, toplam_dikey_hýz);

        if (transform.position.x > 1.85f)
        {
            Vector3 right_limit = new Vector3(1.85f, transform.position.y);
            transform.position = right_limit;
        }//sað sýnýr
        if (transform.position.x < -1.85f)
        {
            Vector3 left_limit = new Vector3(-1.85f, transform.position.y);
            transform.position = left_limit;
        }//sol sýnýr
    }
   
}
