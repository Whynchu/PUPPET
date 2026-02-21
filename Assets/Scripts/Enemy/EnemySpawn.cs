using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject[] EnemyType;
    public Transform[] spawnPoints;
    public PlayerLevelMgr lvl;
    public int spawnRate;
    int Srate;
    public int maxEnemies;



    private void Start()
    {
        GetComponent<GenericTimer>().timer1 =Srate;
        GetComponent<GenericTimer>().timer2 = 0;
        lvl = FindFirstObjectByType<PlayerLevelMgr>();
    }
    private void FixedUpdate()
    {
        Srate = spawnRate * 10;
        if (GetComponent<GenericTimer>().timer2 == 0)
        {
            if (GetComponent<GenericTimer>().timer1 == 0)
            {
                if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
                {
                    if (lvl.playerLvl < 5)
                    {
                        _ = Instantiate(EnemyType[0], spawnPoints[Random.Range(0, 1)].transform.position, Quaternion.identity);
                        GetComponent<GenericTimer>().timer1 = Srate;
                    }
                    if (lvl.playerLvl < 10 && lvl.playerLvl >= 5)
                    {
                        Srate = 18;
                        _ = Instantiate(EnemyType[1], spawnPoints[Random.Range(2, spawnPoints.Length)].transform.position, Quaternion.identity);
                        GetComponent<GenericTimer>().timer1 = Srate +5;
                        maxEnemies = 4;
                    }
                    if (lvl.playerLvl >= 10 && lvl.playerLvl < 20)
                    {
                        Srate = 15;
                        _ = Instantiate(EnemyType[1], spawnPoints[Random.Range(2, spawnPoints.Length)].transform.position, Quaternion.identity);
                        GetComponent<GenericTimer>().timer1 = Srate;

                        _ = Instantiate(EnemyType[0], spawnPoints[Random.Range(0, 1)].transform.position, Quaternion.identity);

                        if (Random.Range(0, 100) > 80)
                        {
                            _ = Instantiate(EnemyType[2], spawnPoints[Random.Range(2, spawnPoints.Length)].transform.position, Quaternion.identity);
                            GetComponent<GenericTimer>().timer1 = Srate;
                        }
                        maxEnemies = 15;

                    }
                    if(lvl.playerLvl >= 20)
                    {
                        Srate = 10;
                        _ = Instantiate(EnemyType[2], spawnPoints[Random.Range(2, spawnPoints.Length)].transform.position, Quaternion.identity);
                        _ = Instantiate(EnemyType[3], spawnPoints[Random.Range(2, spawnPoints.Length)].transform.position, Quaternion.identity);
                        GetComponent<GenericTimer>().timer1 = Srate;
                        maxEnemies = 5;
                    }
          
                }
            }
        }

    }
    void spawnNewEnemy()
    {

        if (GetComponent<GenericTimer>().timer1 == 0)
        {
            if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
            {
                Instantiate(EnemyType[0], spawnPoints[0].transform.position, Quaternion.identity);
                GetComponent<GenericTimer>().timer1 = Srate;
            }
            GetComponent<GenericTimer>().timer2 = 0;
        }
    }
}
