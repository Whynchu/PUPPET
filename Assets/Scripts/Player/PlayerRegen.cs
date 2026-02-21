using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRegen : MonoBehaviour
{
    public int rate, regen;
    int Timer;
    HpMgr hp;

    private void Awake()
    {
        hp = GetComponent<HpMgr>();
    }
    private void FixedUpdate()
    {
        if (Timer == 0 && hp.curHP < hp.maxHP)
        {
            hp.curHP += (int)(hp.maxHP/100)+regen;
            Timer += rate;
        }

        if(Timer > 0)
        {
            Timer-= 1;
        }
    }
}
