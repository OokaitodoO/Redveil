using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpdateAnimation : MonoBehaviour
{
    private Animator playerAnimator;
    // private CapsuleCollider playerCapsule;

    private void Start()
    {
        if (!playerAnimator)
            playerAnimator = GetComponent<Animator>();
        // if (!playerCapsule)
        //     playerCapsule = GetComponent<CapsuleCollider>();
    }

    #region Movement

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


    private readonly string isDashing = "isDashing";
    public void Dash(Animator animator, CapsuleCollider capsuleCollider)
    {
        animator.SetBool(isDashing, true);
        Physics.IgnoreLayerCollision(6, 8, true);
    }
    public void FocusDash(Animator animator, CapsuleCollider capsuleCollider)
    {
        animator.SetBool(isDashing, true);
        Physics.IgnoreLayerCollision(6, 8, true);
    }
    public void ResetDash()
    {
        playerAnimator.SetBool(isDashing, false);
        Physics.IgnoreLayerCollision(6, 8, false);
    }
    

    public void Attack(Animator animator, string animName,int state)
    {
        animator.SetInteger(animName, state);
    }

    public void Jump()
    {
        playerAnimator.SetBool("isJumping", true);
    }
    
    public void Landed()
    {
        playerAnimator.SetBool("isJumping", false);
    }

    public void Falling()
    {
        //play animation
        
    }

    #endregion

    #region Action

    private readonly string isHealing = "isHealing";
    public void Healing()
    {
        playerAnimator.SetBool(isHealing, true);
    }
    public void ResetHealing()
    {
        playerAnimator.SetBool(isHealing, false);
    }

    private readonly string changingWaepon = "ChangingWeapon";
    public void ChangeWeapon()
    {
        playerAnimator.SetBool(changingWaepon, true);
    }
    public void ResetChangingWeapon()
    {
        playerAnimator.SetBool(changingWaepon, false);
    }

    private readonly string HoldGun = "HoldGun";
    public void HoldingGun()
    {
        playerAnimator.SetBool(HoldGun, true);
    }
    public void CancelHoldGun()
    {
        playerAnimator.SetBool(HoldGun,false);
    }
    
    public void Aim()
    {
        
    }

    public void ChangeToSword()
    {
        
    }

    public void ChangeToGun()
    {
        
    }

    public void ChangeToAxe()
    {
        
    }
    
    #endregion
    
    
}
