using System.Security.Cryptography;
using UnityEngine;

public class CameraScript : MonoBehaviour
{

    [SerializeField] Transform player;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(player.position.x, player.position.y, -2);
    }
}
