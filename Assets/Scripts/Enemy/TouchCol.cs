using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchCol : MonoBehaviour
{

    public bool stillTouching;
    public int DMGlag;

    private void FixedUpdate()
    {
        if (GetComponent<GenericTimer>().timer1 > 0)
        {

        }
        if (stillTouching)
        {
            if (GetComponent<GenericTimer>().timer1 == 0)
            {
                GetComponent<GenericTimer>().timer1 = DMGlag;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D Collision)
    {
        if (GetComponent<GenericTimer>().timer1 == 0)
        {
            if (Collision.tag == "Player")
            {
                stillTouching = true;

                GetComponent<GenericTimer>().timer1 = DMGlag;
            }

        }
        else
        {

        }
    }
    private void OnTriggerStay2D(Collider2D Collision)
    {
        if (GetComponent<GenericTimer>().timer1 == 0)
        {
            if (Collision.tag == "Player")
            {
                stillTouching = true;

                GetComponent<GenericTimer>().timer1 = DMGlag;
            }
        }
    }
    void OnTriggerExit2D(Collider2D Collision)

    {
        if (Collision.tag == "Player")
        {
            stillTouching = false;

        }
    }
        
    
}
