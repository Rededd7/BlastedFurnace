using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public GameObject PauseMenu;
    public void OpenMenu()
    {
        PauseMenu.SetActive(true);
    }
    public void CloseMenu()
    {
        PauseMenu.SetActive(false);
    }
}
