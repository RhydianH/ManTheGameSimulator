using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class movementScript : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] float speed = 5f;

    float Yval;
    float Xval;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Player Movement
        Yval = Input.GetAxisRaw("Vertical");
        Xval = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(Xval, Yval) * speed;
    }
}
