using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soul : MonoBehaviour
{
    public string Name;
    public int lvl, hp, baseMp, vit, wis, spd, str, lck;
    HpMgr HP;
    MpMgr MP;
    PlayerLevelMgr lvlMgr;
    AttackMgr atk;
    public int accuracy;
    public bool ISGROUNDED;


    void Awake()
    {
        HP = FindFirstObjectByType<HpMgr>();
        MP = FindFirstObjectByType<MpMgr>();
        atk = FindFirstObjectByType<AttackMgr>();
        lvlMgr = FindFirstObjectByType<PlayerLevelMgr>();
        vitality();

    }
    private void Start()
    {
        HP.maxHP = hp;
        MP.maxMP = baseMp;
    }

    private void FixedUpdate()
    {
        lvlMgr.playerLvl = lvl;
        if (lvlMgr.lvlUp==true)
        {
            vit += 1;
            str += 1;
            vitality();
        }
        vitality();
        HP.maxHP = hp;
    }

    void vitality()
    {
        hp = (((int)(vit * (lvl + lvl) * (int)(float)lvl / 2) / 10) / 2) + 25;
    }

}
