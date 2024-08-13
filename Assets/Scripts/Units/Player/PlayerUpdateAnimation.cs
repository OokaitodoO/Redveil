using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpdateAnimation : MonoBehaviour
{
    public void Run()
    {
        
    }

    public void Idle()
    {
        
    }

    //need to blend animation
    private float _norWalkY = 0;
    private float _norWalkX = 0;
    public void NorWalk(Animator animator, Rigidbody rb, Vector3 direction)
    {
        _norWalkY = Mathf.Abs(direction.z);
        _norWalkX = direction.x;

        if (_norWalkY > 1)
        {
            _norWalkY = 1;
        }
        else if (_norWalkY < -1)
        {
            _norWalkY = -1;
        }
        
        animator.SetFloat("y", _norWalkY);
        animator.SetFloat("x", _norWalkX);
    }

    //need to blend animation
    public void FocusWalk(Animator animator, float x, float y)
    {
        //limit X
        if (x >= 1)
        {
            x = 1;
        }
        else if (x <= -1)
        {
            x = -1;
        }
        //limit Y
        if (y >= 1)
        {
            y = 1;
        }
        else if(y <= -1)
        {
            y = -1;
        }
        
        //update walk animator
        animator.SetFloat("x", x);
        animator.SetFloat("y", y);
    }

    public void Roll()
    {
        
    }

    public void Attack(Animator animator, string animName,int state)
    {
        animator.SetInteger(animName, state);
    }

    public void Jump()
    {
        
    }
}
