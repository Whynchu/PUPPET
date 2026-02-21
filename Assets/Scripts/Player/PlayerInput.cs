using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{

    string O = "O", X = "X", S = "S", T = "T", L1 = "L1", R1 = "R1", Option = "Options";
    string DY = "DYaxis", DX = "DXaxis", Yaxis = "Yaxis", Xaxis = "Xaxis";

    public bool O_down, X_down, S_down, T_down, L1_down, R1_down, Option_down;

    public bool releaseLR;
    public bool release;
    public bool releaseXY;

    public bool LRDown;
    public bool inpDown;

    public float DY_dir, DX_dir, yInput, xInput;


    GenericTimer Timer;

    public int releaseTime;


    private void Awake()
    {
        Timer = GetComponent<GenericTimer>();
    }



    private void Update()
    {
        //bool check during update will check per click for player input. usable in menus;
        updateButtons();

    }

    private void FixedUpdate()
    {
        //this is to check if player has released a button for X frames;
        //inputDown is called here!!! only avaiable 1 frame currently;
        timers();

    }

    public void updateButtons()
    {
        DY_dir = Input.GetAxis(DY);
        DX_dir = Input.GetAxis(DX);
        yInput = Input.GetAxis(Yaxis);
        xInput = Input.GetAxis(Xaxis);

        if (yInput == 0 && xInput == 0)
        {
            releaseXY = true;
        }
        else
        {
            releaseXY = false;
        }
        if (O_down == true || X_down == true || S_down == true || T_down == true)
        {
            Timer.timer3 = releaseTime;

        }

        if (L1_down == true || R1_down == true || Option_down == true)
        {
            Timer.timer1 = releaseTime;

        }

        if (Input.GetButton(O))
        {
            O_down = true;
        }
        else
        {
            O_down = false;
        }

        if (Input.GetButton(X))
        {
            X_down = true;
        }
        else
        {
            X_down = false;
        }

        if (Input.GetButton(S))
        {
            S_down = true;
        }
        else
        {
            S_down = false;
        }

        if (Input.GetButton(T))
        {
            T_down = true;
        }
        else
        {
            T_down = false;
        }


        if (Input.GetButton(L1))
        {
            L1_down = true;
        }
        else
        {
            L1_down = false;
        }


        if (Input.GetButton(R1))
        {
            R1_down = true;
        }
        else
        {
            R1_down = false;
        }

        if (Input.GetButtonDown(Option))
        {
            Option_down = true;
        }
        else
        {
            Option_down = false;
        }

    }

    public void timers()
    {


        if (releaseLR)
        {
            Timer.timer2 += 2;
        }

        if (Timer.timer2 == 2)
        {
            LRDown = true;


        }
        else
        {
            LRDown = false;
        }


        if (Timer.timer1 > 0)
        {
            releaseLR = true;
            Timer.timer1 -= 1;

        }

        if (Timer.timer1 <= 0)
        {
            releaseLR = false;
        }

        if (Timer.timer3 > 0)
        {
            release = true;
            Timer.timer3 -= 1;

        }

        if (Timer.timer3 <= 0)
        {
            release = false;
        }

        if (release)
        {
            Timer.timer4 += 2;
        }

        if (Timer.timer4 == 2)
        {
            inpDown = true;


        }
        else
        {
            inpDown = false;
        }
        if (Timer.timer4 >= releaseTime)
        {

            Timer.timer4 = releaseTime;

        }
        if (release == false)
        {
            Timer.timer4 = 0;
        }

        if (Timer.timer2 >= releaseTime)
        {

            Timer.timer2 = releaseTime;

        }
        if (releaseLR == false)
        {
            Timer.timer2 = 0;
        }

    }
}

