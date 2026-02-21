using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatetoString : MonoBehaviour
{

    public GameObject StateText, comboTxt;

    StateMgr stateMgr;
    AtkState atkState;
    public string curState, comboAtk;

    private void Awake()
    {
        stateMgr = FindFirstObjectByType<StateMgr>();

    }
    // Update is called once per frame
    void FixedUpdate()
    {
        curState = stateMgr.State.ToString();


        StateText.GetComponent<TMPro.TextMeshProUGUI>().text = curState;


        if (FindFirstObjectByType<DebugManager>().DEBUG)
        {
            StateText.SetActive(true);

        }

        else
        {
            StateText.SetActive(false);

        }
    }

}
