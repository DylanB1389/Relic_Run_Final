using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathFloor : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the player touched the lava
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player fell to their death!");

            // Option 1: Reload the current scene (kills player)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

            // Option 2: Disable the player (instant death)
            // other.gameObject.SetActive(false);

            // Option 3: Call a custom death method if using health
            // other.GetComponent<PlayerHealth>()?.Die();
        }
    }
}
