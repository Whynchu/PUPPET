using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMgr : MonoBehaviour
{
    private GameObject PlayerInput;
    public float State;
    private bool DEBUGMODE;
    [HideInInspector]
    public bool O_down;
    [HideInInspector]
    public bool X_down;
    [HideInInspector]
    public bool S_down;
    [HideInInspector]
    public bool T_down;
    [HideInInspector]
    public bool LB_down;
    [HideInInspector]
    public bool RB_down;
    private GenericTimer Timer;
    public float LastState;
    PlayerInput input;
    PlayerAnimation pAnim;

    private void Awake()
    {
        PlayerInput = GameObject.FindGameObjectWithTag("PlayerInput");
        input = PlayerInput.GetComponent<PlayerInput>();
        pAnim = FindFirstObjectByType<PlayerAnimation>();
    }

    void FixedUpdate()
    {
        O_down = input.O_down;
        X_down = input.X_down;
        S_down = input.S_down;
        T_down = input.T_down;
        LB_down = input.L1_down;
        RB_down = input.R1_down;

        if (State <= 1)
        {
            // Button Assignments
            if ((O_down == true) && (X_down == false) && (S_down == false) && (T_down == false) && (LB_down == false) && (RB_down == false))
            {
                State = 1;
                LastState = 1;
            }

            if ((O_down == false) && (X_down == true) && (S_down == false) && (T_down == false) && (LB_down == false) && (RB_down == false))
            {
                State = 2;
                LastState = 2;
            }

            if ((X_down == false) && (O_down == false) && (S_down == true) && (T_down == false) && (LB_down == false) && (RB_down == false))
            {
                State = 3;
                LastState = 3;
            }

            if ((X_down == false) && (O_down == false) && (S_down == false) && (T_down == true) && (LB_down == false) && (RB_down == false))
            {
                State = 4;
                LastState = 4;
            }

            if ((X_down == false) && (O_down == false) && (S_down == false) && (T_down == false) && (LB_down == true) && (RB_down == false))
            {
                State = 5;
                LastState = 5;
            }

            if ((X_down == false) && (O_down == false) && (S_down == false) && (T_down == false) && (LB_down == false) && (RB_down == true))
            {
                State = 6;
                LastState = 6;
            }





            //release
            if ((O_down == false) && (X_down == false) && (S_down == false) && (T_down == false) && (LB_down == false) && (RB_down == false))
            {
                pAnim.Run = false;
                State = 0;
            }

        }

        //Assign float
        if (State == 1)
        {
            if ((O_down == true) && (X_down == true))
            {
                State = 1.2f;
                LastState = 1.2f;
            }

            if ((O_down == true) && (T_down == true))
            {
                State = 1.4f;
                LastState = 1.4f;
            }
            if ((O_down == true) && (LB_down == true))
            {
                State = 5.1f;
                LastState = 5.1f;
            }
        }

        if (State == 2)
        {
            if ((X_down == true) && (O_down == true))
            {
                State = 2.1f;
            }

            if ((X_down == true) && (S_down == true))
            {
                State = 2.3f;
            }
        }

        if (State == 3)
        {
            if ((S_down == true) && (X_down == true))
            {
                State = 3.2f;
            }

            if ((S_down == true) && (T_down == true))
            {
                State = 3.4f;
            }
        }

        if (State == 4)
        {
            if ((T_down == true) && (S_down == true))
            {
                State = 4.3f;
            }

            if ((T_down == true) && (O_down == true))
            {
                State = 4.1f;
            }
        }

        if (State == 5)
        {
            if ((LB_down == true) && (O_down == true))
            {
                State = 5.1f;
            }
            if ((LB_down == true) && (X_down == true))
            {
                State = 5.2f;
            }
            if ((LB_down == true) && (S_down == true))
            {
                State = 5.3f;
            }
            if ((LB_down == true) && (T_down == true))
            {
                State = 5.4f;
            }
            if ((LB_down == true) && (RB_down == true))
            {
                State = 5.6f;
            }
        }
        if (State == 6)
        {
            if ((RB_down == true) && (O_down == true))
            {
                State = 6.1f;
            }
            if ((RB_down == true) && (X_down == true))
            {
                State = 6.2f;
            }
            if ((RB_down == true) && (S_down == true))
            {
                State = 6.3f;
            }
            if ((RB_down == true) && (T_down == true))
            {
                State = 6.4f;
            }
            if ((LB_down == true) && (RB_down == true))
            {
                State = 6.5f;
            }
        }
        if (State == 5.6f)
        {
            if ((LB_down == true) && (RB_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) && (RB_down == false))
            {
                State = 0;
            }
            if ((LB_down == true) && (RB_down == false))
            {
                State = 5;
            }

        }
        if (State == 6.5f)
        {
            if ((LB_down == true) && (RB_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) || (RB_down == false))
            {
                State = 0;
            }
            if ((RB_down == true) && (LB_down == false))
            {
                State = 6;
            }
        }

        //O X
        if (State == 1.2f)
        {
            if ((O_down == true) && (X_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((O_down == false) || (X_down == false))
            {
                State = 0;
            }
            if ((O_down == true) && (X_down == false))
            {
                State = 1;
            }
        }
        //O T
        if (State == 1.4f)
        {
            if ((O_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((O_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((O_down == true) && (T_down == false))
            {
                State = 1;
            }
        }

        //X O
        if (State == 2.1f)
        {
            if ((O_down == true) && (X_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((O_down == false) || (X_down == false))
            {
                State = 0;
            }
            if ((X_down == true) && (O_down == false))
            {
                State = 2;
            }
        }
        //X S
        if (State == 2.3f)
        {
            if ((X_down == true) && (S_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((X_down == false) || (S_down == false))
            {
                State = 0;
            }
            if ((X_down == true) && (S_down == false))
            {
                State = 2;
            }
        }

        //S X
        if (State == 3.2f)
        {
            if ((X_down == true) && (S_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((X_down == false) || (S_down == false))
            {
                State = 0;
            }
            if ((S_down == true) && (X_down == false))
            {
                State = 3;
            }
        }
        //S T
        if (State == 3.4f)
        {
            if ((S_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((S_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((S_down == true) && (T_down == false))
            {
                State = 3;
            }
        }

        //T S
        if (State == 4.3f)
        {
            if ((S_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((S_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((T_down == true) && (S_down == false))
            {
                State = 4;
            }
        }
        //T O
        if (State == 4.1f)
        {
            if ((O_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((O_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((T_down == true) && (O_down == false))
            {
                State = 4;
            }
        }

        if (State == 5.1f)
        {
            if ((LB_down == true) && (O_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) || (O_down == false))
            {
                State = 0;
            }
            if ((LB_down == true) && (O_down == false))
            {
                State = 5;
            }
        }
        if (State == 5.2f)
        {
            if ((LB_down == true) && (X_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) || (X_down == false))
            {
                State = 0;
            }
            if ((LB_down == true) && (X_down == false))
            {
                State = 5;
            }
        }
        if (State == 5.3f)
        {
            if ((LB_down == true) && (S_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) || (S_down == false))
            {
                State = 0;
            }
            if ((LB_down == true) && (S_down == false))
            {
                State = 5;
            }
        }
        if (State == 5.4f)
        {
            if ((LB_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((LB_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((LB_down == true) && (T_down == false))
            {
                State = 5;
            }
        }
        if (State == 6.1f)
        {
            if ((RB_down == true) && (O_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((RB_down == false) || (O_down == false))
            {
                State = 0;
            }
            if ((RB_down == true) && (O_down == false))
            {
                State = 6;
            }
        }
        if (State == 6.2f)
        {
            if ((RB_down == true) && (X_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((RB_down == false) || (X_down == false))
            {
                State = 0;
            }
            if ((RB_down == true) && (X_down == false))
            {
                State = 6;
            }
        }
        if (State == 6.3f)
        {
            if ((RB_down == true) && (S_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((RB_down == false) || (S_down == false))
            {
                State = 0;
            }
            if ((RB_down == true) && (S_down == false))
            {
                State = 6;
            }
        }
        if (State == 6.4f)
        {
            if ((RB_down == true) && (T_down == true))
            {
                if (DEBUGMODE)
                {
                    Debug.Log("");
                }
            }
            if ((RB_down == false) || (T_down == false))
            {
                State = 0;
            }
            if ((RB_down == true) && (T_down == false))
            {
                State = 6;
            }
        }

        if ((O_down == false) && (X_down == false) && (S_down == false) && (T_down == false) && (LB_down == false) && (RB_down == false))
        {
            if (State >= 1.1f)
            {
                State = 0;
            }
        }


    }
}
