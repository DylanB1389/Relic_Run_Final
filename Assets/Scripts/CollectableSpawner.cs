using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    public GameObject collectablePrefab;  // Assign in inspector
    public Transform spawnPoint;          // Where to spawn the collectable
    private bool hasSpawned = false;

    public void SpawnCollectable()
    {
        if (!hasSpawned && collectablePrefab != null && spawnPoint != null)
        {
            Instantiate(collectablePrefab, spawnPoint.position, spawnPoint.rotation);
            hasSpawned = true;
        }
    }
}
