using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnmyHpMgr : MonoBehaviour
{
    public int maxHP, curHP, dmgDealt;
    public GameObject Enemy, HP, UImanager;

    float HPpercent;
    float StoredPercent;

    public bool hit, displayTxt;

    AttackMgr playeratk;
    [HideInInspector]
    public GenericTimer Timer;
    Animator anim;
    EnemySoul soul;
    ExpMgr exp;
    SpriteRenderer rend;





    private void Awake()
    {
        Timer = GetComponent<GenericTimer>();
        curHP = maxHP;
        playeratk = FindFirstObjectByType<AttackMgr>();
        anim = Enemy.GetComponentInChildren<Animator>();
        soul = Enemy.GetComponent<EnemySoul>();
        exp = Enemy.GetComponentInChildren<ExpMgr>();
        rend = Enemy.GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        HPpercent = StoredPercent;
        StoredPercent = (((float)((int)((((float)curHP / (float)maxHP)) * 100f)) / 100f));

        if (hit == true)
        {
            Timer.timer1 = 3;
            Timer.timer2 = 30;
        }

        if (HP != null)
        {
            HP.GetComponent<Image>().fillAmount = HPpercent;
        }


        if (curHP > 0)
        {
            if (Timer.timer1 > 0)
            {
                hit = false;

                dmgDealt = playeratk.DmgCalc;
                displayTxt = true;

                Timer.timer1 -= 1;

                if (dmgDealt > 0)
                {

                    curHP -= dmgDealt;
                }
            }
        }

        if (Timer.timer2 > 0)
        {
            if (!soul.isDying)
            {
                Timer.timer2 -= 1;
                Timer.timer3 += 1;
            }

        }
        if (curHP <= 0)
        {
            if (Timer.timer4 == 0)
            {
                Timer.timer4 = 24;
                anim.SetBool("death", true);
                Destroy(UImanager);
            }
            if (Timer.timer4 > 0)
            {
                Timer.timer4 -= 1;
            }
            if (Timer.timer4 == 12)
            {
                soul.isDying = true;
                exp.gotIt = (true);
            }

            if (Timer.timer4 == 1)
            {
                soul.isDying = true;
                rend.enabled = false;

                die();
            }
        }

    }
    public void die()
    {
        if (gameObject != null)
        {
            Destroy(Enemy, 0.1f);

        }
    }
}
