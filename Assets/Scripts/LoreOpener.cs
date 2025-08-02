using UnityEngine;

public class LoreOpener : MonoBehaviour
{
    public GameObject lorePanel;

    public void ShowLore()
    {
        lorePanel.SetActive(true);
    }

    public void HideLore()
    {
        lorePanel.SetActive(false);
    }
}
