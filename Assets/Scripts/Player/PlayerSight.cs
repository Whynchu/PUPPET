using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSight : MonoBehaviour
{
    GameObject Player;
    public bool EnemySpotted;
    GenericTimer Timer;
    public GameObject Enemy;
    public GameObject OldFriend;
    public List<GameObject> enemies;
    public int enemyCount;

    private void Awake()
    {
        GetComponent<BoxCollider2D>();
        Timer = GetComponent<GenericTimer>();
        enemies = new List<GameObject>();

    }

    private void FixedUpdate()
    {
        if (Timer.timer1 > 0)
        {
            EnemySpotted = true;
            Timer.timer1 -= 1;
        }
        if (Timer.timer1 == 1)
        {
            Timer.timer2 += 1; 
        }
        if (Timer.timer2 == 0)
        {
            if (enemies.Contains(null))
            {
                EnemySpotted = false;
            }
        }
        enemyCount = enemies.Count;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == ("Enemy"))
        {
            Enemy = col.gameObject;
            Timer.timer1 = 12;
            EnemySpotted = true;
            enemies.Add(col.gameObject);
            if (col.GetComponent<EnemySoul>().isDying == true)
            {
                enemies.Remove(col.gameObject);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.tag == ("Enemy"))
        {
            Timer.timer1 = 12;
            EnemySpotted = true;
            if (col.GetComponent<EnemySoul>().isDying == true)
            {
                enemies.Remove(col.gameObject);
            }
        }

    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == ("Enemy"))
        {
            Enemy = null;
            OldFriend = col.gameObject;
            enemies.Remove(col.gameObject);
        }
    }
}
