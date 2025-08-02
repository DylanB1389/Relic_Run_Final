using UnityEngine;
using UnityEngine.AI;

public class DragonChase : MonoBehaviour
{
    public Transform player; // Drag your Player here in the inspector
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}
