using UnityEngine;

public class enemyHealthScript : MonoBehaviour
{
    [SerializeField] int health = 1;

    enemyMovementScript eas;

    SpriteRenderer spriteRenderer;

    [SerializeField] GameObject enemyAttackRange, coin, bullet, healthPack;

    BoxCollider2D boxCollider_Self;

    [SerializeField] Sprite Dead;

    bool hasSpawnedItem = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider_Self = GetComponent<BoxCollider2D>();
        eas = GetComponent<enemyMovementScript>();
    }

    // Update is called once per frame
    void Update()
    {

        if (health < 1)
        {
            enemyAttackRange.SetActive(false);
            spriteRenderer.sprite = Dead;
            eas.enabled = false;
            boxCollider_Self.enabled = false;

            int random = Random.Range(0, 4);

            if (!hasSpawnedItem)
            {
                Instantiate(coin, transform.position, transform.rotation);

                if (random == 1)
                {
                    Instantiate(coin, transform.position, transform.rotation);
                    hasSpawnedItem = true;
                }
                if (random == 2)
                {
                    Instantiate(bullet, transform.position, transform.rotation);
                    hasSpawnedItem = true;
                }
                if (random == 3)
                {
                    Instantiate(healthPack, transform.position, transform.rotation);
                    hasSpawnedItem = true;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Weapon")
        {
            health -= 1;
        }
    }
}
