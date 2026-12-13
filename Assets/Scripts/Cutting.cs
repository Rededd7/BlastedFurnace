using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class Cutting : MonoBehaviour, IInteractable
{
    public GameObject PlayerOBJ, orient, campous, interacdetecc;
    public GameObject MainCamera, CameraHolder;
    public Transform Camer;
    public Transform faca;
    public GameObject fakfak, maomao;
    public GameObject Mao;
    public TextMeshProUGUI exit;
    public Transform target, POSPOTFAC;
    public Transform targetii;
    public static bool isCutting = false;
    public GameObject AIO, BATAT;
    public static bool CanCut = true;
    public Hand naif, han;
    //elementos UI
    public LoseHealth corac;
    public ProgressBar barrinha;
    public GameObject txt;
    public TextMeshProUGUI scor;
    public GameObject ProgBar;
    public GameObject Helth;
    public TextMeshProUGUI dmgtex;
    private string saveFood;
    public static float minBar;

    public bool CanInteract()
    {
        if ((FoodHolder.comida == "Garlic" || FoodHolder.comida == "Potato" || FoodHolder.comida == "CrushedGarlic" || FoodHolder.comida == "DicedPotato") && isCutting == false)
        {
            return true;
        }
        else return false;
    }
    public void Interact()
    {
        Vector3 oldpos = faca.position;
        if (CanCut == true)
        {
            Helth.SetActive(true);
            fakfak.SetActive(false);
            maomao.SetActive(false);
            minBar = 0.1875f;
            isCutting = true;
            PauseController.SetPause(true);
            PlayerOBJ.SetActive(false);
            interacdetecc.SetActive(false);
            orient.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            orient.SetActive(false);
            campous.SetActive(false);
            faca.gameObject.SetActive(true);
            ProgBar.SetActive(true);
            CameraHolder.transform.position = Camer.position;
            MainCamera.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            if (FoodHolder.comida == "Garlic")
            {
                garlec();
                
            }
            if(FoodHolder.comida == "Potato")
            {
                poteto();
            }
            saveFood = FoodHolder.comida;

        }
        else
        {
            Quitar();
            faca.position = oldpos;
        }


    }
    public void Quitar()
    {
        Helth.SetActive(false);
        fakfak.SetActive(true);
        maomao.SetActive(true);
        PauseController.SetPause(false);
        PlayerOBJ.SetActive(true);
        AIO.SetActive(false);
        BATAT.SetActive(false);
        orient.SetActive(true);
        campous.SetActive(true);
        Mao.SetActive(false);
        ProgBar.SetActive(false);
        CanCut = true;
        exit.text = "Press E to interact";
        faca.gameObject.SetActive(false);
    }
    void garlec()
    {
        Mao.SetActive(true);
        faca.gameObject.SetActive(true);
        AIO.SetActive(true);
        faca.rotation = Quaternion.Euler(0f, 0f, -80f);
        faca.position = target.position;
        Mao.transform.rotation = Quaternion.Euler(0f, -90f, 90f);
        Mao.transform.position = targetii.position;
    }
    void poteto()
    {
        faca.gameObject.SetActive(true);
        faca.position = POSPOTFAC.position;
        BATAT.SetActive(true);
       /* faca.rotation = Quaternion.Euler(0f, 0f, 0f);
        faca.position = AIO.transform.position;*/
    }
    void Update()
    {
        if(FoodHolder.amount >= 1 && isCutting == true)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
            {
                barrinha.Segura();
                txt.SetActive(false);
            }
            else if(CanCut == false)
            {
                txt.SetActive(false);
            }
            else
            {
                txt.SetActive(true);
            }
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
            {
                if (ProgressBar.rotAngle <= minBar && ProgressBar.rotAngle >= 0.0625)
                {
                    string[,] comboText =
                    {
                        { "GOOD", "GREAT", "AWESOME", "AMAZING", "PERFECT"}
                    };
                    
                    ProgressBar.multiplier += 0.5f;
                    string currentScore = comboText[0, (5 - FoodHolder.amount)];
                    scor.text = currentScore;
                    FoodHolder.amount -= 1;
                    CameraHolder.GetComponent<CameraShake>().ShakeMe();
                    minBar -= 0.01f;
                    if (FoodHolder.comida == "Potato")
                    {
                        naif.CrushFull();
                        faca.position = POSPOTFAC.position;
                    }
                    else if (FoodHolder.comida == "Garlic")
                    {
                        han.CrushFull();
                        Mao.transform.position = POSPOTFAC.position;
                    }
                }
                else
                {
                    corac.LoseHelth();
                    if(LoseHealth.helth == 3)
                    {
                        dmgtex.text = "Try Again";
                    }
                    else if (ProgressBar.rotAngle < 0.0625)
                    {
                        dmgtex.text = "OUCH";
                    }
                    else if(ProgressBar.rotAngle > 0.1875)
                    {
                        dmgtex.text = "NOT ENOUGH";
                    }
                }
                ProgressBar.currBar = 10;
            }
        }
        else if(FoodHolder.amount < 1 && isCutting == true)
        {
            isCutting = false;
            CanCut = false;
            FoodHolder.amount = FoodHolder.projectedAmount;
            if(saveFood == "Garlic")
            {
                FoodHolder.comida = "CrushedGarlic";
            }
            else if(saveFood == "Potato")
            {
                FoodHolder.comida = "DicedPotato";
            }
            interacdetecc.SetActive(true);
            ProgressBar.multiplier = 1;
            exit.text = "Press E to exit";
        }
    }
}
