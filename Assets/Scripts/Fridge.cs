using TMPro;
using UnityEngine;

public class Fridge : MonoBehaviour, IInteractable
{
    public bool menuOpen;
    public GameObject geladeiraMenu;
    public TMP_InputField amountType;
    public TextMeshProUGUI quan;
    public GameObject TOOMUCH;
    public bool CanInteract()
    {
        return !menuOpen;
    }
    public void Interact()
    {
        if(menuOpen == false)
        {
            PauseController.SetPause(true);
            geladeiraMenu.SetActive(true);
        }
    }

    // Update is called once per frame
    void Start()
    {
        menuOpen = false;
        geladeiraMenu.SetActive(false);
        TOOMUCH.SetActive(false);
    }
    public void CloseMenu()
    {
        geladeiraMenu.SetActive(false);
        menuOpen = false;
        PauseController.SetPause(false);
        
    }
    public void Alho()
    {
         string userinp = amountType.text;
         if(userinp == "")
         {
            quan.text = "Insert Amount (max 5)";
         }
        else if(int.Parse(amountType.text) > 5)
        {
            TOOMUCH.SetActive(true);
        }
        else
        {
            if (FoodHolder.comida != "Garlic")
            {
                FoodHolder.amount = int.Parse(amountType.text);
                FoodHolder.comida = "Garlic";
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
    public void Peru()
    {
        string userinp = amountType.text;
        if (userinp == "")
        {
            quan.text = "Insert Amount (max 1)";
        }
        else if (int.Parse(amountType.text) > 1)
        {
            TOOMUCH.SetActive(true);
        }
        else {
            if (FoodHolder.comida != "Turkey")
            {
                FoodHolder.amount = int.Parse(amountType.text);
                FoodHolder.comida = "Turkey";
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
    public void Leite()
    {
        string userinp = amountType.text;
        if (userinp == "")
        {
            quan.text = "Insert Amount (max 500)";
        }
        else if (int.Parse(amountType.text) > 500)
        {
            TOOMUCH.SetActive(true);
        }
        else
        {
            if (FoodHolder.comida != "Milk")
            {
                FoodHolder.amount = int.Parse(amountType.text);
                FoodHolder.comida = "Milk";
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
