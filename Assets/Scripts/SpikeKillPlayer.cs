using UnityEngine;

public class SpikesKillPlayer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched spikes! 💀");
            Destroy(other.gameObject); // Replace with your custom death logic if needed
        }
    }
}
