using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    // Reference to the player's transform.
    public Transform player;

    // Reference to the NavMeshAgent component.
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        // Get the NavMeshAgent component.
        navMeshAgent = GetComponent<NavMeshAgent>();

        if (navMeshAgent == null)
        {
            Debug.LogError("NavMeshAgent is missing on this GameObject.");
        }

        if (player == null)
        {
            Debug.LogWarning("Player reference is not assigned.");
        }
    }

    void Update()
    {
        // Make sure everything is assigned and valid
        if (player != null && navMeshAgent != null && navMeshAgent.isActiveAndEnabled)
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
}
