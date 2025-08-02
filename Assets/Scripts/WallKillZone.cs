using UnityEngine;
using UnityEngine.SceneManagement; // for reloading the scene

public class KillOnTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched the wall! You're dead.");
            // Replace this with whatever your death logic is
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
