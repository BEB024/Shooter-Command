using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    FirstPersonController player; // Reference to the player object
    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        player = FindFirstObjectByType<FirstPersonController>(); // Find the player object in the scene, so the agents will come after the player directly
    }

    void Update()
    {
        agent.SetDestination(player.transform.position); // Set the destination of the NavMeshAgent to the player's position
    }
}
