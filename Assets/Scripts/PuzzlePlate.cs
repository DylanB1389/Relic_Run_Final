using UnityEngine;

public class PuzzlePlate : MonoBehaviour
{
    public int plateID; // Unique ID for each plate
    public PuzzleManager puzzleManager;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {

            activated = true;

            puzzleManager.PlateActivated(plateID);

            // Make the pressure plate disappear
            gameObject.SetActive(false); // Hides the plate
            // Or use Destroy(gameObject); if you want to remove it completely
        }
    }
}
