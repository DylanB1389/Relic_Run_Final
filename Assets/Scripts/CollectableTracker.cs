using UnityEngine;

public class CollectibleTracker : MonoBehaviour
{
    public int collectedCount = 0;

    public int wallUnlockAt = 14;
    public int dragonDespawnAt = 15;

    public GameObject wallToUnlock;
    public GameObject dragon;

    private bool wallUnlocked = false;
    private bool dragonDespawned = false;

    public void AddCollectible()
    {
        collectedCount++;
        Debug.Log("Collected: " + collectedCount);

        if (!wallUnlocked && collectedCount >= wallUnlockAt)
        {
            UnlockWall();
        }

        if (!dragonDespawned && collectedCount >= dragonDespawnAt)
        {
            DespawnDragon();
        }
    }

    private void UnlockWall()
    {
        wallUnlocked = true;

        if (wallToUnlock != null)
        {
            wallToUnlock.SetActive(false);
            Debug.Log("Wall unlocked!");
        }
    }

    private void DespawnDragon()
    {
        dragonDespawned = true;

        if (dragon != null)
        {
            Destroy(dragon);
            Debug.Log("Dragon despawned!");
        }
    }
}
