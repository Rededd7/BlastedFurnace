using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public void RestartScene()
    {
        // Reloads the currently active scene using its build index
        SceneManager.LoadScene("SampleScene");
        FoodHolder.comida = "";
        FoodHolder.amount = 0;
    }
}
