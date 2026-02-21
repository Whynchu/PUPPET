using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanForTarget : MonoBehaviour
{

    public Vector2 scout2, seen2;

    private void Awake()
    {

        GetComponent<CapsuleCollider2D>().size.Set(5, 3.75f);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            GetComponentInParent<EnemySoul>().playerSpotted = true;

            GetComponent<CapsuleCollider2D>().size = (seen2);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {

            if (collision.gameObject != null)
            {
                if (GetComponentInParent<EnemySoul>() != null)
                    {
                    GetComponentInParent<EnemySoul>().playerSpotted = false;

                    GetComponent<CapsuleCollider2D>().size = (scout2);
                }
            }
        

        }
    }
}
