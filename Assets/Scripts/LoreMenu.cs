using UnityEngine;

public class LoreMenu : MonoBehaviour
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
