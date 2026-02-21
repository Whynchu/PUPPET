using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    public GameObject footstepobject;
    FootSteps steps;
    AudioSource stepsource;

    [HideInInspector]
    public string[] staticDirections = { "Static N", "Static NW", "Static W", "Static SW", "Static S", "Static SE", "Static E", "Static NE" };
    [HideInInspector]
    public string[] runDirections = { "Run N", "Run NW", "Run W", "Run SW", "Run S", "Run SE", "Run E", "Run NE" };
    [HideInInspector]
    public string[] walkDirections = { "Walk N", "Walk NW", "Walk W", "Walk SW", "Walk S", "Walk SE", "Walk E", "Walk NE" };

    private string[] atkDirections = { "Atk N", "Atk NW", "Atk W", "Atk SW", "Atk S", "Atk SE", "Atk E", "Atk NE" };

    private string[] dashDirections = { "Dash N", "Dash NW", "Dash W", "Dash SW", "Dash S", "Dash SE", "Dash E", "Dash NE" };

    [HideInInspector]
    public int lastDirection;

    public bool Run;
    public bool Atk;
    public bool Dash;

    StateMgr steMgr;
    AtkState atkSte;
    PlayerInput input;
    PlayerMovement pMove;

    private void Awake()
    {
        steps = footstepobject.GetComponent<FootSteps>();
        stepsource = footstepobject.GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        if (FindFirstObjectByType<DebugManager>().DEBUG == true)
        {

            float result1 = Vector2.SignedAngle(Vector2.up, Vector2.right);
            Debug.Log("R1 " + result1);

            float result2 = Vector2.SignedAngle(Vector2.up, Vector2.left);
            Debug.Log("R2 " + result2);

            float result3 = Vector2.SignedAngle(Vector2.up, Vector2.down);
            Debug.Log("R3 " + result3);
        }
        steMgr = FindFirstObjectByType<StateMgr>();
        atkSte = FindFirstObjectByType<AtkState>();
        input = FindFirstObjectByType<PlayerInput>();
        pMove = FindFirstObjectByType<PlayerMovement>();

    }

    //MARKER each direction will match with one string element
    //MARKER We used direction to determine their animation
    public void SetDirection(Vector2 _direction)
    {
        string[] directionArray = null;

        if (_direction.magnitude < 0.01)//MARKER Character is static. And his velocity is close to zero
        {

            if (Atk == false)
            {
                if (!Dash)
                {
                    directionArray = staticDirections;
                }
                else
                {
                    directionArray = dashDirections;
                }
            }
            else
            {
                directionArray = atkDirections;

            }
        }
        else
        {



            if (!input.releaseXY)
            {
                if (!Atk)
                {
                    if (!Dash)
                    {
                        if (Run == false)
                        {
                            directionArray = walkDirections;

                            lastDirection = DirectionToIndex(_direction);//MARKER Get the index of the slcie from the direction vector
                        }
                        else
                        {
                            directionArray = runDirections;

                            lastDirection = DirectionToIndex(_direction);
                        }
                    }
                    else
                    {
                        directionArray = dashDirections;
                    }
                }
                else
                {
                    directionArray = atkDirections;

                    lastDirection = DirectionToIndex(_direction);
                }
            }
            else
            {
                if (!Atk)
                {
                    if (Dash)
                    {
                        directionArray = dashDirections;
                    }
                    else
                    {
                        directionArray = staticDirections;
                    }
                }
                else
                {

                    directionArray = atkDirections;

                }
            }
        }

        anim.Play(directionArray[lastDirection]);
    }

    //MARKER Converts a Vector2 direction to an index to a slcie around a circle
    //CORE this goes in a counter-clock direction
    private int DirectionToIndex(Vector2 _direction)
    {
        Vector2 norDir = _direction.normalized;//MARKER return this vector with a magnitude of 1 and get the normalized to an index

        float step = 360 / 8;//MARKER 45 one circle and 8 slices//Calcuate how many degrees one slice is 
        float offset = step / 2;//MARKER 22.5//OFFSET help us easy to calcuate and get the correct index of the string array

        float angle = Vector2.SignedAngle(Vector2.up, norDir);//MARKER returns the signed angle in degrees between A and B

        angle += offset;//Help us easy to calcuate and get the correct index of the string array

        if (angle < 0)//avoid the negative number 
        {
            angle += 360;
        }

        float stepCount = angle / step;
        return Mathf.FloorToInt(stepCount);
    }

    private void FixedUpdate()
    {
        if (steMgr.State == 1)
        {
            Run = true;
        }
        else
        {
            Run = false;
        }
        if (atkSte.comboState > 0)
        {
            Atk = true;
        }
        else
        {
            Atk = false;
        }
        if (pMove.atkMove)
        {
            Dash = true;
        }
        else
        {
            Dash = false;
        }



    }

    private void LeaveAtk()
    {

        Atk = false;

    }
    private void pauseAnim()
    {
        return;
    }

    void Step()
    {
        stepsource.clip = steps.Steps[UnityEngine.Random.Range(0,3)];
        stepsource.PlayOneShot(stepsource.clip);
        stepsource.Play();
    }

}
