using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform cameraPosition;
    void Update()
    {
        if(PauseController.IsGamePaused != true)
        {
            transform.position = cameraPosition.position;
        }
    }
}
