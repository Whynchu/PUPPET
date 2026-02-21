using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitTxt : MonoBehaviour
{
    public GameObject Enemy;
    EnemySoul soul;
    string dmgDisplay;
    public int dmgTaken;
    MeshRenderer meshRend;
    TMPro.TextMeshPro Txt;
    HpMgr hpMgr;
    public int Timer1;
    public bool hit;
    public int frames;
    float ogFontSize;
    Vector3 origin;
    Color32 Fade;
    Color32 ogClr;
    AttackMgr atkMgr;

    GameObject Player;


    private void Awake()
    {
        hpMgr = FindFirstObjectByType<HpMgr>();
        atkMgr = FindFirstObjectByType<AttackMgr>();
        meshRend = GetComponent<MeshRenderer>();
        Txt = GetComponent<TMPro.TextMeshPro>();
        origin = new Vector3(0, 0.2f, 0);
        Fade = new Color32(0, 0, 0, 10);
        ogClr = Txt.color;
        Player = GameObject.FindGameObjectWithTag("Player");
        soul = Enemy.GetComponent<EnemySoul>();
        ogFontSize = Txt.fontSize;
    }

    private void FixedUpdate()
    {

        if (dmgTaken > 0)
        {
            dmgDisplay = dmgTaken.ToString();

        }
        else
        {
            dmgDisplay = ("miss");
        }

        if (hit)
        {
            
            Timer1 = frames;
            meshRend.enabled = true;
            Txt.text = dmgDisplay;
            hit = false;


        }
        if (Timer1 == frames)
        {
            meshRend.enabled = true;
            transform.position = Player.transform.position + new Vector3(Random.Range(-0.25f, 0.25f), -0.75f, 0);
        }

        if (Timer1 > 0)
        {
            transform.position -= (origin / 15);
            Timer1 -= 1;
            if (Timer1 > frames - 4)
            {
                Txt.fontSize += 0.1f;
            }
            if (Timer1 < 12)
            {
                Txt.fontSize -= 0.05f;
            }
            if (Timer1 < 15)
            {
                Txt.color -= Fade;
            }
        }
        if (Timer1 <= 0 && !hit)
        {
            Txt.color = ogClr;
            Txt.fontSize = ogFontSize;
            
            meshRend.enabled = false;
            Timer1 = 0;

        }
    }
}
