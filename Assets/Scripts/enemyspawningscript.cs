using UnityEngine;

public class enemyspawningscript : MonoBehaviour
{

    [SerializeField] GameObject enemy;

    float timer = 5f;
    float countup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (countup < timer)
        {
            countup += Time.deltaTime;
        }
        else
        {
            Instantiate(enemy, transform.position, transform.rotation);
            
            countup = 0f;
        }
    }
}
