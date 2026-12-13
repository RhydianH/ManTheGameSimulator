using UnityEngine;
using UnityEngine.AI;

public class enemyMovementScript : MonoBehaviour
{

    [SerializeField] GameObject target;

    public int speed;

    public NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        target = GameObject.FindGameObjectWithTag("Player");

        agent.updateRotation = false;
    }

    // Update is called once per frame
    void Update()
    {
        agent.speed = speed;

        agent.SetDestination(target.transform.position);
    }
}
