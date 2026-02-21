using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonUI : MonoBehaviour
{
    public GameObject O;
    public GameObject X;
    public GameObject S;
    public GameObject T;
    public GameObject L1;
    public GameObject R1;
    public GameObject Foot;
    public float CurState;

    private void FixedUpdate()
    {
        CurState = FindFirstObjectByType<StateMgr>().State;
        if (CurState > 0)
        {
            if (CurState == 1.2f || CurState == 1.4f || CurState == 2.1f || CurState == 4.1f || CurState == 1 || CurState == 5.1f || CurState == 6.1f)
            {
                O.SetActive(true);
            }
            else
            {
                O.SetActive(false);
            }

            if (CurState == 2.1f || CurState == 2.3f || CurState == 3.2f || CurState == 1.2f || CurState == 2 || CurState == 5.2f || CurState == 6.2f)
            {
                X.SetActive(true);
            }
            else
            {
                X.SetActive(false);
            }

            if (CurState == 3.2f || CurState == 3.4f || CurState == 2.3f || CurState == 4.3f || CurState == 3 || CurState == 5.3f || CurState == 6.3f)
            {
                S.SetActive(true);
            }
            else
            {
                S.SetActive(false);
            }

            if (CurState == 4.3f || CurState == 4.1f || CurState == 3.4f || CurState == 1.4f || CurState == 4 || CurState == 5.4f || CurState == 6.4f)
            {
                T.SetActive(true);
            }
            else
            {
                T.SetActive(false);
            }

            if (CurState == 5.1f || CurState == 5.2f || CurState == 5.3f || CurState == 5.4f || CurState == 5 || CurState == 6.5f || CurState == 5.6f)
            {
                L1.SetActive(true);
            }
            else
            {
                L1.SetActive(false);
            }

            if (CurState == 6.1f || CurState == 6.2f || CurState == 6.3f || CurState == 6.4f || CurState == 6 || CurState == 6.5f || CurState == 5.6f)
            {
                R1.SetActive(true);
            }
            else
            {
                R1.SetActive(false);
            }
        }

        else
        {
            O.SetActive(false);
            X.SetActive(false);
            S.SetActive(false);
            T.SetActive(false);
            L1.SetActive(false);
            R1.SetActive(false);
        }
        if (CurState == 0 || CurState == 1)
        {
            Foot.SetActive(true);
        }
        else
        {
            Foot.SetActive(false);
        }
    }
}
