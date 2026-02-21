using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MpMgr : MonoBehaviour
{
  public float HPpercent;
    public int maxMP;
    public int minMP;
    public int curMP;
    private string sMax;
    private string sCur;
    public GameObject MPimg;
    public bool DEBUG;

    private void FixedUpdate()
    {
        DEBUG = Object.FindFirstObjectByType<DebugManager>().DEBUG;

        sCur = curMP.ToString();
        sMax = maxMP.ToString();
        HPpercent = ((float)curMP / (float)maxMP);
        MPimg.GetComponent<Image>().fillAmount = HPpercent;
        
        if (curMP > maxMP)
        {
            curMP = maxMP;
        }
        if (curMP < minMP)
        {
            curMP = minMP;
        }

        if (DEBUG)
        {
           if (FindFirstObjectByType<StateMgr>().State == 5.3f)
            {
                if (curMP > minMP)
                {
                    curMP -= 2;
                }
            }

            if (FindFirstObjectByType<StateMgr>().State == 5.4f)
            {
                if (curMP < maxMP)
                {
                    curMP += 2;
                }
            }
        }
    }
}
