using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayerLevelMgr : MonoBehaviour
{

    public int playerLvl;
    private string Lvl;
    public int curExp;
    public int overExp;
    public int minExp;
    public int maxExp;
    public float expPercent;
    public GameObject expBar;
    public GameObject lvlTxt;
    private Soul soul;
    private GenericTimer Timer;
    public int waitFrames;
    TMPro.TextMeshProUGUI tmp;
    Image ExpGauge;
    DebugManager DEBUG;
    StateMgr sMan;
    HpMgr hpMan;
    public bool lvlUp;

    private void Awake()
    {
        soul = FindFirstObjectByType<Soul>();
        Timer = GetComponent<GenericTimer>();
        maxExp = 100;
        ExpGauge = expBar.GetComponent<Image>();
        tmp = lvlTxt.GetComponent<TMPro.TextMeshProUGUI>();
        sMan = FindFirstObjectByType<StateMgr>();
        DEBUG = FindFirstObjectByType<DebugManager>();
        hpMan = FindFirstObjectByType<HpMgr>();
    }
    private void FixedUpdate()
    {
        Lvl = playerLvl.ToString();

        expPercent = ((float)curExp / (float)maxExp);

        tmp.text = Lvl;

        ExpGauge.fillAmount = Mathf.Lerp(ExpGauge.fillAmount, expPercent, (10f * Time.deltaTime));

        if (curExp > maxExp)
        {
            lvlUp = true;
            overExp = (curExp - maxExp);

            if (overExp > 0)
            {
                curExp = (0 + overExp);
                overExp = 0;
            }

            maxExp = (maxExp + (maxExp / (10)));
            soul.lvl += 1;



        }
        else
        {
            lvlUp = false;
        }

        if (DEBUG.DEBUG == true)
        {
            if (Timer.timer1 == 0)
            {
                if (playerLvl < 99)
                {
                    if (sMan.State == 6.1f)
                    {
                        curExp = maxExp + 1;
                        Timer.timer1 = waitFrames;
                    }
                }
                if (sMan.State == 6.2f)
                {

                        curExp = 0;
                        maxExp = 100;
                        playerLvl = 1;
                        hpMan.maxHP = 20;
                        Timer.timer1 = waitFrames;
                    
                }
            }
            
        }
    }

    void expTick()
    {

    }

}
