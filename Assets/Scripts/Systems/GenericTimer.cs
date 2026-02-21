using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericTimer : MonoBehaviour
{
    public int timer1, timer2, timer3, timer4;

    private void FixedUpdate()
    { 
        Count();
    }

    void Count()
    {

        if (timer1 > 0)
        {
            timer1 -= 1;
        }
        else
        {
            timer1 = 0;
            return;
        }
        if (timer2 > 0)
        {
            timer2 -= 1;
        }
        else
        {
            timer2 = 0;
            return;
        }
        if (timer3 > 0)
        {
            timer3 -= 1;
        }
        else
        {
            timer3 = 0;
            return;
        }
        if (timer4 > 0)
        {
            timer4 -= 1;
        }
        else
        {
            timer4 = 0;
            return;
        }
    }
}
