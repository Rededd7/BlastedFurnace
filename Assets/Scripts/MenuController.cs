using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public static bool runningTime;
    void Start()
    {
        menuCanvas.SetActive(false);
        runningTime = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if(!menuCanvas.activeSelf && PauseController.IsGamePaused)
            {
                return;
            }
            menuCanvas.SetActive(!menuCanvas.activeSelf);
            PauseController.SetPause(menuCanvas.activeSelf);
            runningTime = !runningTime;
        }
    }
}
