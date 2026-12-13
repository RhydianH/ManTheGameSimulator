using UnityEngine;

public class bulletScript : MonoBehaviour
{
    public float speed = 20f;

    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = transform.up * speed;

        transform.rotation = Quaternion.Euler(0, 0, 90);

        //transform.up = direction;
    }

    float timer = 2f;
    float countup = 0f;
    private void Update()
    {
        

        if (countup < timer)
        {
            countup += Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
