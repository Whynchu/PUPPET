using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HpMgr : MonoBehaviour
{
    public float HPpercent, StoredPercent;
    public int maxHP, minHP, curHP, dmgTaken;
    private string sMax, sCur;
    private float lerpSpeed;
    public GameObject HPimg, HPtxt;
    public bool Hit, DEBUG;
    DebugManager debugMgr;
    StateMgr sMan;
    TMPro.TextMeshProUGUI tmp;
    Image hpImg;
    GenericTimer Timer;
    Soul soul;
    HitTxt txt;
    SpriteDmg sprite;

    private void Awake()
    {
        debugMgr = FindFirstObjectByType<DebugManager>();
        sMan = FindFirstObjectByType<StateMgr>();
        tmp = HPtxt.GetComponent<TMPro.TextMeshProUGUI>();
        hpImg = HPimg.GetComponent<Image>();
        Timer = GetComponent<GenericTimer>();
        soul = FindFirstObjectByType<Soul>();
        curHP = soul.hp;
        txt = FindFirstObjectByType<HitTxt>();
        sprite = FindFirstObjectByType<SpriteDmg>();

    }


    private void FixedUpdate()
    {
        DEBUG = debugMgr.DEBUG;

        sCur = curHP.ToString();
        sMax = maxHP.ToString();
        HPpercent = StoredPercent;

        lerpSpeed = 3f * Time.deltaTime;


        StoredPercent = (((float)((int)((((float)curHP / (float)maxHP)) * 100f)) / 100f));
       // hpImg.fillAmount = HPpercent;
        hpImg.fillAmount = Mathf.Lerp(hpImg.fillAmount, HPpercent, lerpSpeed);
        tmp.text = (sCur);

        if (curHP > maxHP)
        {
            curHP = maxHP;
        }
        if (curHP <= minHP)
        {

            curHP = 0;

        }
        if (Hit)
        {
            Timer.timer2 = 1;
            Hit = false;
        }
        else
        {
            if (Timer.timer2 > 0)
            {
                Timer.timer2 -= 1;
            }
            else
            {
                Timer.timer2 = 0;
            }
        }

        if (Timer.timer2 > 0)
        {
            Dmg();
        }

        if (debugMgr.DEBUG)
        {
            if (sMan.State == 5.2f)
            {
                if (curHP > minHP)
                {
                    if (Timer.timer1 == 0)
                    {
                        if (maxHP < 100)
                        {
                            curHP -= (maxHP / (maxHP - (maxHP / 20)));
                            Timer.timer1 = 2;
                        }
                        else
                        {
                            curHP -= (maxHP / 100);
                            Timer.timer1 = 1;
                        }
                    }
                }
            }

            if (sMan.State == 5.1f)
            {

                if (curHP < maxHP)
                {
                    if (Timer.timer1 == 0)
                    {
                        if (maxHP < 100)
                        {
                            curHP += (maxHP / (maxHP - (maxHP / 20)));
                            Timer.timer1 = 2;
                        }
                        else
                        {
                            curHP += (maxHP / 100);
                            Timer.timer1 = 1;
                        }
                    }
                }
            }
        }
    }

    void Dmg()
    {
        curHP -= dmgTaken;

        if (dmgTaken > 0)
        {
            sprite.ouch = true;
        }

        return;
    }
}
