using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class playerSlowDown : MonoBehaviour
{
    public int slowDownMult = 17;

    public bool isPlayerEffected = false;

    public float slowDownLength = 5;

    [SerializeField] Slider slowDownMeter;

    bool isSlowingDown = false;

    [SerializeField] PlayerInformation playerInfo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        slowDownMeter.maxValue = slowDownLength;

        if (slowDownMeter.value <= 0)
        {
            isSlowingDown = true;

        }
        else
        {
            isSlowingDown = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("enemy");

        if (Input.GetKey(KeyCode.Space) && !isSlowingDown)
        {
            foreach (GameObject enemy in enemyObjects)
            {
                enemy.TryGetComponent<enemyMovementScript>(out enemyMovementScript enemyMovement);
                //enemy.TryGetComponent<enemyAttackScript>(out enemyAttackScript enemyAttack);


                //enemyAttack.enabled = false;
                enemyMovement.speed = slowDownMult;
            }

            slowDownMeter.value -= Time.deltaTime;
        }

        else
        {
            foreach (GameObject enemy in enemyObjects)
            {
                enemy.TryGetComponent<enemyMovementScript>(out enemyMovementScript enemyMovement);
                //enemy.TryGetComponent<enemyAttackScript>(out enemyAttackScript enemyAttack);


                //enemyAttack.enabled = true;
                enemyMovement.speed = 30;
            }

            Invoke(nameof(slowDownRecharge), 1f);
        }
    }

    void slowDownRecharge()
    {
        slowDownMeter.value += Time.deltaTime * 10;
    }

    public void sandevistan()
    {
        if (playerInfo.moneys >= 500)
        {
            slowDownMult = 2;
            playerInfo.moneys -= 500;
        }
    }

    public void standArrow()
    {
        if (playerInfo.moneys >= 1000)
        {
            slowDownMult = 0;
            playerInfo.moneys -= 1000;
        }

        
    }

    public void addTime()
    {
        if (playerInfo.moneys >= 10)
        {
            slowDownLength += 1;
            playerInfo.moneys -= 10;
        }
    }
}
