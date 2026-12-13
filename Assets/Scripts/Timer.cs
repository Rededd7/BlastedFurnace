using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    public static float remainingTime = 0;
    public static bool runningTime = true;
    // Update is called once per frame
    void Update()
    {
        if (MenuController.runningTime == true)
        {
            remainingTime += Time.deltaTime;
            timerText.text = remainingTime.ToString();
        }
    }
}
