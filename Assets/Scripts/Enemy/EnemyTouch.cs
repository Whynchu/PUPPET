using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTouch : MonoBehaviour
{
    public GameObject Enemy;
    private TouchCol self;
    public bool confirmHitPlayer;
    public int touchDmgWait;
    public int touchDmg;
    private HpMgr playerHpMan;
    

    private void Awake()
    {      
        self = Enemy.GetComponent<TouchCol>();
        playerHpMan = FindFirstObjectByType<HpMgr>();
    }

    private void FixedUpdate()
    {
        touchDmgWait = Enemy.GetComponent<GenericTimer>().timer1;

        if (touchDmgWait == self.DMGlag -1)
        {
           playerHpMan.curHP -= touchDmg;
        }

        if (touchDmgWait < self.DMGlag && touchDmgWait > 0)
        {
            confirmHitPlayer = true;
        }
        else
        {
            confirmHitPlayer = false;
        }



    }
}
