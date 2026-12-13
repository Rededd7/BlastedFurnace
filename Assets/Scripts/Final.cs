using TMPro;
using UnityEngine;

public class Final : MonoBehaviour
{
    public TextMeshProUGUI finalscore;
    private void Start()
    {
        MenuController.runningTime = false;
        finalscore.text = "Time:" + Timer.remainingTime.ToString();
    }

}
