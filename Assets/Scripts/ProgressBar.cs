using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    private Image radialProgressBar;
    public static float currBar;
    public float maxBar;
    public Transform imagem;
    public static float multiplier;
    public static float rotAngle;
    [SerializeField]public Image areaCerta;
    private void Awake()
    {
        radialProgressBar = GetComponent<Image>();
    }
    void Start()
    {
        maxBar = 10;
        currBar = maxBar;
        multiplier = 1;
    }
    public void Segura()
    {
        if(currBar > 0)
        {
            rotAngle = (currBar / maxBar);
            currBar -= (Time.deltaTime * 5 * multiplier);
            radialProgressBar.fillAmount = (1f - rotAngle);
            areaCerta.fillAmount = Cutting.minBar - 0.0625f;
            imagem.rotation = Quaternion.Euler(0f, 0f, (-11.5f) + (360f*rotAngle));
        }
    }
}
