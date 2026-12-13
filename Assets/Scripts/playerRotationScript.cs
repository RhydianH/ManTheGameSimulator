using UnityEngine;

public class playerRotationScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Character looks at the screen

        Vector2 mousescreenpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (mousescreenpos - (Vector2)transform.position).normalized;

        transform.up = direction;
    }
}
