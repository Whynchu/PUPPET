using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMarker : MonoBehaviour
{
    public List <GameObject> fellowEnemies;
    GameObject player;
    public GameObject self;
    AttackMgr atkMgr;
    SpriteRenderer marker;
    StateMgr steMgr;
   public  GameObject targetEnemy;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        marker = GetComponent<SpriteRenderer>();
        atkMgr = player.GetComponentInChildren<AttackMgr>();
        steMgr = FindFirstObjectByType<StateMgr>();
        

    }

    private void FixedUpdate()
    {
        targetEnemy = atkMgr.targetEnemy;
        if (atkMgr.targetEnemy != null)
        {
            if (atkMgr.targetEnemy == self)
            {
                marker.enabled = true;
            }

        }
        else
        {
            marker.enabled = false;
        }


    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Enemy")
        {
            fellowEnemies.Add(col.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Enemy")
        {
            fellowEnemies.Remove(col.gameObject);
        }
    }
}
