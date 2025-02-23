using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetAnimation : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    // override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    // {
    //     
    // }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.IsName("Rolling"))
        {
            animator.SetBool("isRolling", false);
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerMovementController>();
            player.EndRolling();
        }
        else if (stateInfo.IsName("Attack"))
        {
            animator.SetBool("isAttacking", false);
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.EndAttack();
        }
        else if (stateInfo.IsName("Healing"))
        {
            animator.SetBool("isHealing", false);
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.DecreasePotion();
            player.HealHP();
        }
        else if (stateInfo.IsName("Recovery"))
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.SetCanDamage(true);
            animator.SetBool("isKnocking", false);
        }
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
