using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{

    public void OnClique()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
