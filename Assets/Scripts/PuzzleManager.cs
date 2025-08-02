using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public GameObject door;
    public int[] correctSequence = { 1, 2, 3 }; // Correct plate order
    private int currentStep = 0;

    public void PlateActivated(int id)
    {
        // Prevent index out of bounds
        if (currentStep >= correctSequence.Length)
            return;

        if (id == correctSequence[currentStep])
        {
            Debug.Log("Correct plate: " + id);
            AudioManager.Instance.PlaySound("Correct");
            currentStep++;

            if (currentStep >= correctSequence.Length)
            {
                OpenDoor();
            }
        }
        else
        {
            Debug.Log("Wrong plate: " + id + ". You died!");
            AudioManager.Instance.PlaySound("Wrong");
            KillPlayer(); // Player dies on wrong input
        }
    }

    void OpenDoor()
    {
        Debug.Log("Puzzle solved! Opening door.");
        AudioManager.Instance.PlaySound("Door");

        if (door != null)
        {
            door.SetActive(false); // Hide the door instead of destroying it
        }
    }

    void KillPlayer()
    {
        // Reload the current scene to simulate death
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
