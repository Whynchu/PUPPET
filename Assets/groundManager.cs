using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class groundManager : MonoBehaviour
{

    public int floor;
    public Soul playerSoul;

    private void Start()
    {
        floor = 0;
        {
            playerSoul = GetComponent<Soul>();
        }
    }
    private void Update()
    {
        if (playerSoul != null)
        {
            if (playerSoul.ISGROUNDED == true)
            {
                floor = 0;
            }
        }

    }
}

