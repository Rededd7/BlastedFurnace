using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class Crate : MonoBehaviour, IInteractable
{
    public bool GrabbingPotatoe;
    public GameObject CrateMenu;
    public TMP_InputField amountType;
    public TextMeshProUGUI quan;
    public GameObject TOOMUCH;
    public bool CanInteract()
    {
        return !GrabbingPotatoe;
    }
    public void Interact()
    {
        if (GrabbingPotatoe == false)
        {
            PauseController.SetPause(true);
            CrateMenu.SetActive(true);
        }
    }
    public void CloseMenu()
    {
        CrateMenu.SetActive(false);
        GrabbingPotatoe = false;
        PauseController.SetPause(false);

    }
    public void Poteto()
    {
        string userinp = amountType.text;
        if (userinp == "")
        {
            quan.text = "Insert Amount";
        }
        else if (int.Parse(amountType.text) > 5)
        {
            TOOMUCH.SetActive(true);
        }
        else
        {
            if (FoodHolder.comida != "Potato")
            {
                FoodHolder.amount = int.Parse(amountType.text);
                FoodHolder.comida = "Potato";
                FoodHolder.projectedAmount = FoodHolder.amount;
            }
            else
            {
                FoodHolder.amount += int.Parse(amountType.text);
                FoodHolder.projectedAmount = FoodHolder.amount;
            }
            CloseMenu();
        }
    }
}
