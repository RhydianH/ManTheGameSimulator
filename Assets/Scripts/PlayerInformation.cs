using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerInformation : MonoBehaviour
{

    playerAttackScript pas;

    [Header("Game statistics:")]
    public int currentHealth = 100;
    [Space]
    public int maxHealth = 100;
    [Space]
    public int score = 0;
    [Space]
    public int moneys = 0;
    

    [Header("UI")]
    [SerializeField] Text coinCounter;
    [SerializeField] GameObject pickuptext;
    [SerializeField] Text attackText;
    [SerializeField] Slider healthBar;
    [SerializeField] GameObject shopUI;
    [SerializeField] GameObject restartText;

    playerAttackScript playerAttack;
    [SerializeField] playerRotationScript playerRotation;
    movementScript playerMovement;
    [SerializeField] Sprite dead;
    [SerializeField] SpriteRenderer playerSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAttack = GetComponent<playerAttackScript>();
        playerMovement = GetComponent<movementScript>();
    }

    // Update is called once per frame
    void Update()
    {
        coinCounter.text = "X " + moneys.ToString();

        healthBar.maxValue = maxHealth;

        healthBar.value = currentHealth;

        if(playerAttack.isHoldingGun)
        {
            attackText.text = "(L MOUSE) SHOOT";
        }
        else
        {
            attackText.text = "(L/R MOUSE) PUNCH";
        }

        if (currentHealth <= 0)
        {
            playerAttack.enabled = false;
            playerRotation.enabled = false;
            playerMovement.enabled = false;

            playerSprite.sprite = dead;

            restartText.SetActive(true);

            if (Input.GetKey(KeyCode.R))
            {
                SceneManager.LoadScene("game");
            }

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemyWeapon")
        {
            currentHealth -= 10;
        }

        if(collision.tag == "coin")
        {
            moneys++;

            Destroy(collision.gameObject);
        }

        if (collision.tag == "medpack")
        {
            currentHealth += 10;

            Destroy(collision.gameObject);
        }

        if (collision.tag == "shop")
        {
            playerAttack.enabled = false;
            shopUI.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.tag == "gun")
        {
            
            pickuptext.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "gun")
        {
            pickuptext.SetActive(false);
        }

        if (collision.tag == "shop")
        {
            playerAttack.enabled = true;
            shopUI.SetActive(false);
        }
    }

    public void addMaxHealth()
    {
        if (moneys >= 10)
        {
            maxHealth += 20;
            moneys -= 10;
        }
    }

}
