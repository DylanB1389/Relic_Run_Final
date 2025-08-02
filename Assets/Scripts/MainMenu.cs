using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject lorePanel;
    public GameObject mainMenuUI;

    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }

    public void Openlore()
    {
        lorePanel.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void Closelore()
    {
        lorePanel.SetActive(false);
        mainMenuUI.SetActive(true);
    }

}
