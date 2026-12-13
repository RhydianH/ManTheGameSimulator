using NavMeshPlus.Extensions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class playerAttackScript : MonoBehaviour
{
    //Game objects
    [SerializeField] GameObject hand_L, gun, firePoint, bullet, gunPickup, dropIndicator;

    //Animators for the hands
    Animator animL, animR;

    public Rigidbody2D[] rigidbody2Ds;
    [SerializeField] Text bulletCounter;
    bool lCanAttack = true, canPunch = true;
    int currentBullets;
    [HideInInspector] public bool isHoldingGun = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public bool canShoot = true;

    // Update is called once per frame
    void Update()
    {
        
        if (canPunch)
        {
            if (lCanAttack && Input.GetMouseButtonDown(0))
            {
                animL = hand_L.GetComponent<Animator>();

                hand_L.SetActive(true);

                animL.SetBool("hasPunched", true);

                Invoke(nameof(animationReset), 0.15f);

                lCanAttack = false;
            }
        }

        if (isHoldingGun)
        {
            canPunch = false;
            bulletCounter.text = currentBullets.ToString();
            gun.SetActive(true);
            dropIndicator.SetActive(true);





            if (Input.GetMouseButtonDown(0))
            {
                if (canShoot && currentBullets > 0)
                {
                    Instantiate(bullet, firePoint.transform.position, firePoint.transform.rotation);
                    currentBullets--;
                    
                }
            }

            if (Input.GetKey(KeyCode.Q))
            {
                GameObject gunspawn = GameObject.Instantiate(gunPickup, transform.position, transform.rotation);

                gunspawn.GetComponent<gunInformationScript>().bulletsLeft = currentBullets;

                isHoldingGun = false;
            }
        }
        else
        {
            dropIndicator.SetActive(false);
            canPunch = true;
            bulletCounter.text = "";
            gun.SetActive(false);
        }

    }

    void animationReset()
    {
        if (!lCanAttack)
        {
            animL.SetBool("hasPunched", false);

            Invoke(nameof(attackReset), 0.3f);

            hand_L.SetActive(false);
        }
    }

    void attackReset()
    {
        if (!lCanAttack)
        {
            lCanAttack = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "gun" && Input.GetKey(KeyCode.E))
        {
            gunInformationScript gunInfo = collision.GetComponent<gunInformationScript>();

            isHoldingGun = true;

            currentBullets = gunInfo.bulletsLeft;

            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "bullets")
        {
            currentBullets += 4;
            Destroy(collision.gameObject);
        }
    }
}
