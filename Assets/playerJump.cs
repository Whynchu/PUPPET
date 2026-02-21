using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerJump : MonoBehaviour
{
    public groundManager groundMgr;
    PlayerMovement movementMgr;
    StateMgr steMgr;
    PlayerInput playerInput;

    public int maxHeight;
    public bool JumpButton;
    public bool isGrounded;
    public bool falling;
    public int jumpTime;
    public int Height;
    public int jumpSpd;
    public int fallSpd;


    private void Awake()
    {
        groundMgr = FindFirstObjectByType<groundManager>();
        movementMgr = GetComponent<PlayerMovement>();
        playerInput = FindFirstObjectByType<PlayerInput>();
        steMgr = FindFirstObjectByType<StateMgr>();
    }
    private void FixedUpdate()
    {
        if(steMgr.State == 4)
        {
            if (isGrounded == true)
            {
                if (!playerInput.release)
                {
                    JumpButton = true;
                }
            }
        }

        if (JumpButton == true)
        {
            if (jumpTime == 0 && isGrounded == true)
            {
                jumpTime = maxHeight;
            }
        }
        if (jumpTime > 0)
        {
            jump();
        }
        if (Height == maxHeight && isGrounded == false)
        {
            falling = true;
        }

        if (falling == true)
        { 
            Height -= 1; 
        }

        if (Height <= groundMgr.floor)
        {
            Height = groundMgr.floor;
            isGrounded = true;
            falling = false;
        }

        //Goes into playermovementscript 
        //if (jump.Height > jump.groundMgr.floor)
       // {
       //     if (jump.falling == false)
        //    {
        //        rb.velocity = new Vector2(moveX, moveY + jump.jumpSpd);
       //     }
//
      //      else
       //     {
       //         rb.velocity = new Vector2(moveX, moveY - jump.fallSpd);
         //   }
      //  }








    }

    void jump()
    {
            Height += 1;
            jumpTime -= 1;
            isGrounded = false;
            JumpButton = false;

    }




}
