using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtkState : MonoBehaviour
{
    AttackMgr atkMgr;
    StateMgr stMgr;
    PlayerInput input;

    public float State;
    public int comboState, waitFrames, timer, timer2;
    public bool comboAtk;

    private void Awake()
    {
        atkMgr = FindFirstObjectByType<AttackMgr>();
        stMgr = FindFirstObjectByType<StateMgr>();
        input = FindFirstObjectByType<PlayerInput>();
    }
    void FixedUpdate()
    {
        State = stMgr.State;

        if (comboAtk)
        {
            if (comboState != 3)
            {
                timer2 = waitFrames;
                comboAtk = false;
            }
            else
            {
                timer2 = waitFrames+4;
                comboAtk = false;
            }
        }

        if (comboState > 0)
        {

            if (timer < waitFrames)
            {
                timer += 1;
            }

        }


        if (timer >= waitFrames)
        {

            timer = 0;
        }

        if (timer2 == waitFrames)
        {
            timer = 0;
        }

        if (timer2 > 0)
        {
            timer2 -= 1;
        }

        if (timer2 <= 0)
        {
            timer2 = 0;
            comboState = 0;
        }

    }
}
