using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // ✅ This fixes the IEnumerator error

public class TrapCollectible : MonoBehaviour
{
    public bool isRealCollectible = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isRealCollectible)
            {
                Debug.Log("Collected the real item!");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Wrong item! You died.");
                StartCoroutine(RestartLevelAfterDelay(0.2f));
            }
        }
    }

    private IEnumerator RestartLevelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
