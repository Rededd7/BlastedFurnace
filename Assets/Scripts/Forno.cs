using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Forno : MonoBehaviour, IInteractable
{
    public bool StoveOn;
    public bool CanCook;
    public GameObject PlayerOBJ, orient, campous, interacdetecc;
    public GameObject stoveTray, stovePan;
    public GameObject TrayProj, PanProj;
    public GameObject CamHold;
    public Transform CameraPous;
    public CameraShake camcam;
    public GameObject DIALER, dialerMessagBOX;
    [SerializeField]public TextMeshProUGUI dialerMessag;
    public DialController dialControl;
    public TextMeshProUGUI insertBlanc;
    public bool PanPlaced, TrayPlaced;
    public bool CanChange;
    public int Phase;
    public bool CanInteract()
    {
        if (FoodHolder.comida == "TRAY" || FoodHolder.comida == "PANELA" || CanCook)
        {
            return true;
        }
        else return false;
    }

    // Update is called once per frame
    public void Interact()
    {
        if (CanCook)
        {
            StoveOn = true;
            CanCook = false;
            DIALER.SetActive(true);
            PauseController.SetPause(true);
            PlayerOBJ.SetActive(false);
            interacdetecc.SetActive(false);
            orient.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            orient.SetActive(false);
            campous.SetActive(false);
            CamHold.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            CanChange = true;
            CamHold.transform.position = CameraPous.position;
        }
        else
        {
            if (FoodHolder.comida == "TRAY")
            {
                TrayPlaced = true;
                stoveTray.SetActive(true);
                Tray.IsTrayPickedUp = false;
                TrayProj.SetActive(false);

            }
            if (FoodHolder.comida == "PANELA")
            {
                PanPlaced = true;
                stovePan.SetActive(true);
                Panela.IsPanelaPickedUp = false;
                PanProj.SetActive(false);
            }
            if (PanPlaced && TrayPlaced)
            {
                CanCook = true;
            }
        }
    }
    void Start()
    {
        StoveOn = false;
        CanCook = false;
        stovePan.SetActive(false);
        stoveTray.SetActive(false);
        DIALER.SetActive(false);
        Phase = 0;
        CanChange = false;
        DialController.Anglel = 1f;

    }
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out InteractionDetector player))
        {
            if (FoodHolder.comida == "TRAY")
            {
                insertBlanc.text = "E to place Tray";
            }
            if (FoodHolder.comida == "PANELA")
            {
                insertBlanc.text = "E to place Pan";
            }
            if (CanCook)
            {
                insertBlanc.text = "Press E to CRANK";
            }
        }
    }
    public void ChangePhase()
    {
        if (CanChange == true)
        {
            Phase += 1;
            CanChange = false;
        }
        else
        {
            CanChange = false;
        }
    }
    void Update()
    {
        if (StoveOn)
        {
             camcam.ShakeCont();
             if (Phase == 0)
             {
                dialControl.MODE = 0f;
                CameraShake.shakeAmount = 0f;
                dialerMessagBOX.SetActive(true);
             }
             else if (Phase == 1)
             {
                if (DialController.Anglel > 0.75f)
                {
                    dialControl.MODE = 0.1f;
                    CameraShake.shakeAmount = 0.3f;
                    dialerMessagBOX.SetActive(false);

                }
                else if(DialController.Anglel <= 0.75f)
                {
                    CanChange = true;
                    dialControl.MODE = 0f;
                    CameraShake.shakeAmount = 0.3f;
                    dialerMessagBOX.SetActive(true);

                }
                if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                {
                    dialControl.holl();
                    camcam.ShakeCont();
                }
             }
            else if (Phase == 2)
            {
                if (DialController.Anglel > 0.5f)
                {
                    dialControl.MODE = 0.2f;
                    CameraShake.shakeAmount = 0.4f;
                    dialerMessagBOX.SetActive(false);

                }
                else if (DialController.Anglel <= 0.5f)
                {
                    CanChange = true;
                    dialControl.MODE = 0f;
                    CameraShake.shakeAmount = 0.4f;
                    dialerMessagBOX.SetActive(true);

                }
                if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                {
                    dialControl.holl();
                    camcam.ShakeCont();
                }
            }
            else if (Phase == 3)
            {
                if (DialController.Anglel > 0.003f)
                {
                    dialControl.MODE = 0.3f;
                    CameraShake.shakeAmount = 0.5f;
                    dialerMessagBOX.SetActive(false);

                }
                else if (DialController.Anglel <= 0.003f)
                {
                    CanChange = true;
                    dialControl.MODE = 0f;
                    CameraShake.shakeAmount = 0.5f;
                    dialerMessagBOX.SetActive(true);
                    Timer.runningTime = false;
                    SceneManager.LoadScene("SampleScene 1");
                }
                if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                {
                    dialControl.holl();
                    camcam.ShakeCont();
                }
            }
            /*else if(Phase == 2 && DialController.Anglel > 0.5f)
            {
                dialControl.MODE = 0.08f;
                CameraShake.shakeAmount = 0.4f;
                dialerMessagBOX.SetActive(false);

               if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
               {
                   dialControl.holl();
                   camcam.ShakeCont();
               }
        }
             else if (Phase == 2 && DialController.Anglel <= 0.5f)
             {
                 dialControl.MODE = 0f;
                 CameraShake.shakeAmount = 0.4f;
                 dialerMessagBOX.SetActive(true);

                if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                {
                    dialControl.holl();
                    camcam.ShakeCont();
                }
             }
             else if (Phase == 3 && DialController.Anglel > 0f)
             {
                 dialControl.MODE = 0.1f;
                 CameraShake.shakeAmount = 0.5f;
                 dialerMessagBOX.SetActive(false);

                if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                {
                    dialControl.holl();
                    camcam.ShakeCont();
                }
             }
             else if(Phase == 3 && DialController.Anglel <= 0f)
             {
                 dialControl.MODE = 0f;
                 CameraShake.shakeAmount = 0.6f;
                 dialerMessagBOX.SetActive(true);

             }*/
                
            
        }
    }
}
