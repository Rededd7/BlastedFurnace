using TMPro;
using UnityEngine;

public class Panela : MonoBehaviour, IInteractable
{
    public static bool CanPickUpPan = false;
    public static bool IsPanelaPickedUp;
    public TextMeshProUGUI insertBlank;
    public static bool PotatoIn, MilkIn;
    void Start()
    {
        IsPanelaPickedUp = false;
        CanPickUpPan = false;
    }
    public bool CanInteract()
    {
        if (FoodHolder.comida == "DicedPotato" || FoodHolder.comida == "Milk" || CanPickUpPan)
        {
            return true;
        }
        else return false;
    }
    public void Interact()
    {
        if (CanPickUpPan)
        {
            
            IsPanelaPickedUp = true;
            CanPickUpPan = false;

        }
        else
        {
            if (FoodHolder.comida == "DicedPotato")
            {
                Menu.PotatoInserted += FoodHolder.amount;
                FoodHolder.comida = "";
            }
            if (FoodHolder.comida == "Milk")
            {
                Menu.MilkInserted += FoodHolder.amount;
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
            if (FoodHolder.comida == "DicedPotato")
            {
                insertBlank.text = "E to Insert Potatoes";
            }
            if (FoodHolder.comida == "Milk")
            {
                insertBlank.text = "E to Insert Milk";
            }
        }
    }
}
