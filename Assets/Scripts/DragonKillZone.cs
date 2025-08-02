using UnityEngine;
using UnityEngine.SceneManagement;

public class DragonKillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Replace with your own kill or respawn logic if needed
            Debug.Log("Player touched the dragon!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // resets level
        }
    }
}
