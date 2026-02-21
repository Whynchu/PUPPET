using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathClock : MonoBehaviour
{
    public bool Death;
    public GameObject theDead;
    // Start is called before the first frame update

    private void FixedUpdate()
    {
        if (Death) 
        {
            GetComponent<GenericTimer>().timer1 = 24;
        }
        if (GetComponent<GenericTimer>().timer1 == 1)
        {
            Destroy(theDead);
        }
    }

}
