using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialController : MonoBehaviour
{
    public Transform Dial;
    public Image medidor;
    public TextMeshProUGUI ang;
    public static float currDial;
    public float maxDial;
    public float MODE;
    public float DialSpeed;
    public static bool IsDialing = false;
    public static float Anglel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxDial = currDial = 10f;
    }
    private void Awake()
    {
        medidor = GetComponent<Image>();
    }
    // Update is called once per frame
    public void holl()
    {
        if (currDial > 0)
        {
            Anglel = (currDial / maxDial);
            currDial -= (Time.deltaTime * 5 * MODE);
            medidor.fillAmount = 0.833f * (1 - Anglel);
            Dial.rotation = Quaternion.Euler(0f, 0f, (-150f) + (300f * Anglel));
            ang.text = Anglel.ToString();
        }
    }
}