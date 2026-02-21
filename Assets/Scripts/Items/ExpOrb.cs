using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpOrb : MonoBehaviour
{


    public int orbEXP;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            FindFirstObjectByType<PlayerLevelMgr>().curExp += orbEXP;
            Destroy(this.gameObject);
        }
    }
}
