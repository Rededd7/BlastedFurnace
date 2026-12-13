using System.Collections;
using UnityEngine;

public class LoseHealth : MonoBehaviour
{
    public GameObject Hone, Htwo, Hthree;
    public static int helth = 3;
    public GameObject dmgScreen;
    public Cutting Tauba;
    public void LoseHelth()
    {
        StartCoroutine("HPLoss");
        if (helth <= 0)
        {
            Tauba.Quitar();
            FoodHolder.amount = FoodHolder.projectedAmount;
            Cutting.isCutting = false;
            helth = 3;
        }
    }
    IEnumerator HPLoss()
    {
        helth -= 1;
        dmgScreen.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        dmgScreen.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (helth == 3)
        {
            Hone.SetActive(true);
            Htwo.SetActive(true);
            Hthree.SetActive(true);
        }
        else if (helth == 2)
        {
            Hone.SetActive(true);
            Htwo.SetActive(true);
            Hthree.SetActive(false);
        }
        else if(helth == 1)
        {
             Hone.SetActive(true);
             Htwo.SetActive(false);
             Hthree.SetActive(false);
        }
        else if (helth <= 0)
        {
            Hone.SetActive(false);
            Htwo.SetActive(false);
            Hthree.SetActive(false);
        }
    }
}
