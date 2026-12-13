using Unity.VisualScripting;
using UnityEngine;

public class shopScript : MonoBehaviour
{
    [SerializeField] GameObject itemSpawn, healthPack, bullets, gun;

    [SerializeField] PlayerInformation playerInfo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawnHealth()
    {
        if (playerInfo.moneys >= 15)
        {
            Instantiate(healthPack, itemSpawn.transform.position, transform.rotation);
            playerInfo.moneys -= 15;
        }
    }

    public void spawnBullets()
    {
        if (playerInfo.moneys >= 5)
        {
            Instantiate(bullets, itemSpawn.transform.position, transform.rotation);
            playerInfo.moneys -= 5;
        }
    }

    public void spawnGun()
    {
        if (playerInfo.moneys >= 50)
        {
            Instantiate(gun, itemSpawn.transform.position, transform.rotation);
            playerInfo.moneys -= 50;
        }
    }
}
