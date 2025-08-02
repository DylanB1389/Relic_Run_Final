using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LavaKillPlayer : MonoBehaviour
{
    public TMP_Text loseText; // Drag your "You Lose!" Text object here in Inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched lava!");
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        // Show "You Lose!" text if assigned
        if (loseText != null)
        {
            loseText.text = "You Lose!";
            loseText.gameObject.SetActive(true);
        }

        // Wait 2 seconds before reloading scene
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
