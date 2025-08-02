using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Find the tracker and add to count
            FindObjectOfType<CollectibleTracker>().AddCollectible();

            // Destroy or disable the collectible
            Destroy(gameObject);
        }
    }
}
