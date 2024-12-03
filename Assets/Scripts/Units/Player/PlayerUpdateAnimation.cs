using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpdateAnimation : MonoBehaviour
{
    /*private Animator _playerAnimator;

    public Animator PlayerAnimator
    {
        get
        {
            return _playerAnimator;
        }
    }
    // private CapsuleCollider playerCapsule;

    private void Start()
    {
        if (!_playerAnimator)
            _playerAnimator = GetComponent<Animator>();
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
        _playerAnimator.SetBool(isDashing, false);
        Physics.IgnoreLayerCollision(6, 8, false);
    }
    

    public void Attack(Animator animator, string animName,int state)
    {
        animator.SetInteger(animName, state);
    }

    public void Jump()
    {
        _playerAnimator.SetBool("isJumping", true);
    }
    
    public void Landed()
    {
        _playerAnimator.SetBool("isJumping", false);
    }

    public void Falling()
    {
        //play animation
    }

    public void Knocking()
    {
        var player = GetComponent<PlayerController>();
        _playerAnimator.SetBool("isKnock", true);
        _playerAnimator.SetTrigger("Knock");
        player.DisableMoving();
    }

    public void KnockRecovery()
    {
        var player = GetComponent<PlayerController>();
        player.AbleMoving();
        _playerAnimator.SetBool("isKnock", false);
    }

    #endregion

    #region Action

    private readonly string isHealing = "isHealing";
    public void Healing()
    {
        _playerAnimator.SetBool(isHealing, true);
    }
    public void ResetHealing()
    {
        _playerAnimator.SetBool(isHealing, false);
        var player = GetComponent<PlayerController>();
        player.CancelSlowMoveSpeed();
    }

    private readonly string changingWaepon = "ChangingWeapon";
    public void ChangeWeapon()
    {
        _playerAnimator.SetBool(changingWaepon, true);
    }
    public void ResetChangingWeapon()
    {
        _playerAnimator.SetBool(changingWaepon, false);
    }

    private readonly string HoldGun = "HoldGun";
    public void HoldingGun()
    {
        _playerAnimator.SetBool(HoldGun, true);
    }
    public void CancelHoldGun()
    {
        _playerAnimator.SetBool(HoldGun,false);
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
    
    #endregion*/
    
    
}
