using UnityEngine;

public class OliveOil : MonoBehaviour, IInteractable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool CanInteract()
    {
        if (FoodHolder.comida == "OliveOil") return false;
        else return true;
    }

    // Update is called once per frame
    public void Interact()
    {
        FoodHolder.comida = "OliveOil"; 
        FoodHolder.amount = 1;
    }
}
