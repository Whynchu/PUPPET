using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitAnim : MonoBehaviour
{

    public bool hit;
    GenericTimer Timer;
    public int Frames;
    Animator anim;
    SpriteRenderer render2D;
    public float yOffset;
    public GameObject hpMan;
    PlayerMovement pMove;
    EnemyHpMgr enemyHp;

    // Start is called before the first frame update
    void Awake()
    {
        Timer = GetComponent<GenericTimer>();
        anim = GetComponent<Animator>();
        render2D = GetComponent<SpriteRenderer>();
        pMove = FindFirstObjectByType<PlayerMovement>();
        enemyHp = hpMan.GetComponent<EnemyHpMgr>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (hit)
        {

            if (pMove.lastDir >= 3 && pMove.lastDir <= 5)
            {
                render2D.flipX = true;
            }
            else
            {
                render2D.flipX = false;
            }

            if (hit)
            {
                Timer.timer1 = Frames;

                anim.SetBool("atk", true);
                enemyHp.hit = true;
            }
        }

        if (Timer.timer1 != 0)

        {
            hit = false;
            Timer.timer1 -= 1;

        }
        else
        {

            anim.SetBool("atk", false);
        }

    }
}
