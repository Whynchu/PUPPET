using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpMgr : MonoBehaviour
{

    public int maxHP, curHP;
    public GameObject HP;
    public GameObject HPtxt;
    [HideInInspector]
    public GenericTimer Timer;  
    public int dmg;
    public int dmgDealt;
    private string dmgSt;
    private float HPpercent;
    float StoredPercent;
    Vector3 origin;
    public GameObject Enemy;
    public GameObject UImanager;
    public bool hit;
    public Color32 Normal, Crit;
    public float dmgTextSize, critTextSize;
    TMPro.TextMeshPro tmp;
    private Color32 Fade;
    AttackMgr playeratk;
    PlayerLevelMgr lvlMng;
    Animator anim;
    EnemySoul soul;
    ExpMgr exp;
    SpriteRenderer rend;






    private void Awake()
    {
        Timer = GetComponent<GenericTimer>();
        curHP = maxHP;
        origin = new Vector3(0,0.2f,0);
        Fade = new Color32(0, 0, 0, 3);
        playeratk = FindFirstObjectByType<AttackMgr>();
        lvlMng = FindFirstObjectByType<PlayerLevelMgr>();
        anim = Enemy.GetComponentInChildren<Animator>();
        soul = Enemy.GetComponent<EnemySoul>();
        exp = Enemy.GetComponentInChildren<ExpMgr>();
        rend = Enemy.GetComponent<SpriteRenderer>();
        tmp = HPtxt.GetComponent<TMPro.TextMeshPro>();
    }

    private void FixedUpdate()
    {
        dmgTextSize = tmp.fontSize;

        HPpercent = StoredPercent;
        StoredPercent = (((float)((int)((((float)curHP / (float)maxHP)) * 100f)) / 100f));

        if (hit == true)
        {
            Timer.timer1 = 2;
            Timer.timer2 = 30;
        }

        if (HP != null)
        {
            HP.GetComponent<Image>().fillAmount = Mathf.Lerp(HP.GetComponent<Image>().fillAmount, HPpercent, (10f*Time.deltaTime));
        }


        if (dmgDealt > 0)
        {
            dmgSt = dmgDealt.ToString();
        }
        else
        {
            dmgSt = ("miss");
        }


        if (dmgDealt > playeratk.weapon.dmg * lvlMng.playerLvl/2 +2)
        {


            if (HPtxt.activeSelf == true)
            {
                if (tmp.fontSize < critTextSize)
                {
                    tmp.fontSize += 0.2f;
                }
            }
        }
        else
        {
            tmp.fontSize = 2;
        }

        if (curHP > 0)
        {
            if (Timer.timer1 > 0)
            {

                hit = false;


                dmgDealt = (playeratk.DmgCalc)+ (Random.Range (0,playeratk.DmgCalc/2));


                Timer.timer1 -= 1;
                if (soul.isDying == false)
                {
                    HPtxt.SetActive(true);
                }
                if (dmgDealt > 0)
                {

                    curHP -= dmgDealt;

                }
                if (dmgDealt > lvlMng.playerLvl * 3)
                {
                    tmp.color = Crit;

                }
                else
                {
                    tmp.color = Normal;
                }
            }
        }

        if (Timer.timer2 > 0)
        {
            if (!soul.isDying)
            {
                tmp.text = (dmgSt);
                Timer.timer2 -= 1;
                Timer.timer3 += 1;
            }

        }

        if (Timer.timer3 > 0)
        {

            HPtxt.transform.position += (origin / 15);
            Timer.timer3 -= 1;
            if (soul.isHit == true)
            {
                Timer.timer3 = 0;
                HPtxt.transform.position = transform.parent.position;
            }
            if (Timer.timer2 < 15)
            {
                tmp.color -= Fade;
            }

        }
        else
        {
            if (HP != null)
            {
                HPtxt.transform.position = HP.transform.position;
                HPtxt.SetActive(false);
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
                rend.enabled = false;
            }

            if (Timer.timer4 == 11)
            {
                
                die();
            }
        }

    }
    public void die()
    {
        if (gameObject != null)
        {
            Destroy(Enemy,0.1f);

        }
    }
}
