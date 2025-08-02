using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToStartPortal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Entered portal — returning to start screen.");
            SceneManager.LoadScene(0); // Replace 0 with your start screen scene index
        }
    }
}
