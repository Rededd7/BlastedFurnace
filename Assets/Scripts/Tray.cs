using TMPro;
using UnityEngine;

public class Tray : MonoBehaviour, IInteractable
{
    public static bool CanPickUpTray;
    public static bool IsTrayPickedUp;
    public TextMeshProUGUI insertBlank;
    public static bool TurkeyIn, GarlicIn, OilIn;
    void Start()
    {
        IsTrayPickedUp = false;
        CanPickUpTray = false;
    }
    public bool CanInteract()
    {
        if (FoodHolder.comida == "CrushedGarlic" || FoodHolder.comida == "Turkey" || FoodHolder.comida == "OliveOil" || CanPickUpTray)
        {
            return true;
        }
        else return false;
    }
    public void Interact()
    {
        if (CanPickUpTray == true)
        {
            IsTrayPickedUp = true;
            CanPickUpTray = false;
        }
        else
        {
            if (FoodHolder.comida == "Turkey")
            {
                Menu.TurkeyInserted += FoodHolder.amount;
            }
            if (FoodHolder.comida == "CrushedGarlic")
            {
                Menu.GarlicInserted += FoodHolder.amount;
            }
            if(FoodHolder.comida == "OliveOil")
            {
                Menu.OilInserted += FoodHolder.amount;
            }
            FoodHolder.amount = 0;
            FoodHolder.comida = "";

        }
        insertBlank.text = "Press E to interact";
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out InteractionDetector player))
        {
            if (FoodHolder.comida == "Turkey")
            {
                insertBlank.text = "E to Place Turkey";
            }
            if (FoodHolder.comida == "CrushedGarlic")
            {
                insertBlank.text = "E to Insert Garlic";
            }
            if (FoodHolder.comida == "OliveOil")
            {
                insertBlank.text = "E to Lube";
            }
        }
    }
}
