using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FoodHolder : MonoBehaviour
{
    [SerializeField] public static string comida;
    public static int amount = 0;
    public static int projectedAmount;
    public TextMeshProUGUI FoodHeld, quant;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        comida = "";
        projectedAmount = amount;
    }
    void Update()
    {
        quant.text = amount.ToString();
        if(comida == "CrushedGarlic")
        {
            FoodHeld.text = "Crushed Garlic";
        }
        else if(comida == "DicedPotato")
        {
            FoodHeld.text = "Diced Potato";
        }
        else if (amount <= 0)
        {
            comida = "NONE";
            FoodHeld.text = comida;
        }
        else
        {
            FoodHeld.text = comida;
        }
    }

    // Update is called once per frame
}
