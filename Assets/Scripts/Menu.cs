using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    public bool IsRecipyOpen;
    public GameObject Recipy;
    public GameObject potet, melk, turke;
    public GameObject heldTray, objTray, heldPan, objPan;
    public TextMeshProUGUI WrittenRec;
    public static int TurkeyInserted = 0;
    public static int GarlicInserted = 0;
    public static int OilInserted = 0;
    public static int PotatoInserted = 0;
    public static int MilkInserted = 0;
    public string turkam, garam, oilam, potam, milkam;
    public void OpenRecipies(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (IsRecipyOpen == false)
            {
                IsRecipyOpen = true;
                Recipy.SetActive(true);
            }
            else
            {
                IsRecipyOpen = false;
                Recipy.SetActive(false);
            }
        }
    }
    private void Start()
    {
        turkam = "Turkey";
        garam = "Crushed Garlic";
        oilam = "Olive Oil";
        potam = "Diced Potatoes";
        milkam = "Milk";
    }
    private void Update()
    {
        if(TurkeyInserted == 1)
        {
            turkam = "<s>Turkey</s>";
            Tray.TurkeyIn = true;
            turke.SetActive(true);
        }
        if (GarlicInserted == 5)
        {
            garam = "<s>Crushed Garlic</s>";
            Tray.GarlicIn = true;
        }
        if (OilInserted == 1)
        {
            oilam = "<s>Olive Oil</s>";
            Tray.OilIn = true;
        }
        if (PotatoInserted == 5)
        {
            potam = "<s>Diced Potatoes</s>";
            Panela.PotatoIn = true;
            potet.SetActive(true);
        }
        if (MilkInserted == 500)
        {
            milkam = "<s>Milk</s>";
            Panela.MilkIn = true;
            melk.SetActive(true);
        }
        if (Tray.TurkeyIn && Tray.GarlicIn && Tray.OilIn)
        {
            Tray.CanPickUpTray = true;
        }
        if (Tray.IsTrayPickedUp == true)
        {
            FoodHolder.amount = 1;
            FoodHolder.comida = "TRAY";
            heldTray.SetActive(true);
            objTray.SetActive(false);
        }
        else
        {
            heldTray.SetActive(false);
        }
        if (Panela.PotatoIn && Panela.MilkIn)
        {
            Panela.CanPickUpPan = true;
        }
        if (Panela.IsPanelaPickedUp == true)
        {
            FoodHolder.amount = 1;
            FoodHolder.comida = "PANELA";
            heldPan.SetActive(true);
            objPan.SetActive(false);
        }
        else
        {
            heldPan.SetActive(false);
        }
            WrittenRec.text = (
                "Turkey (tray) \n \n-" + turkam + "\n X " + (1 - TurkeyInserted) //Turkey
                + "\n-" + garam + "\n X " + (5 - GarlicInserted) //Crushed Garlic
                + "\n-" + oilam// Olive Oil
                + "\n \n Mashed Potatoes (Pan) \n \n-" + potam + "\n X " + (5 - PotatoInserted) //Diced Potatoes
                + "\n-" + milkam + "\n X " + (500 - MilkInserted) + "ml" //Milk
                + "\n \n (Press M to close)"
                );
        
    }
}
