using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpMgr : MonoBehaviour
{

    public int EXP;
    public bool gotIt;
    PlayerLevelMgr lvlMng;

    private void Awake()
    {
        lvlMng = FindFirstObjectByType<PlayerLevelMgr>();
    }
    private void FixedUpdate()
    {
        if (gotIt)
        { Reward(); }
    }

    public void Reward()
    {
        lvlMng.curExp += EXP;
        gotIt = false;
        return;
    }
}
