using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Boss : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform movePositionTransform;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Animator Animator;
    [SerializeField] private int atkcount = 0;
    private bool stun;
    [SerializeField] private float cooldown;
    void Awake()
    {
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        navMeshAgent.destination = movePositionTransform.position;
        if (atkcount >= 6)
        {
            Animator.SetBool("IsStun",true);
            Animator.SetBool("IsAttack",false);
            stun = true;
        }
        //Stun
        if (stun)
        {
            navMeshAgent.speed = 0;
            cooldown += Time.deltaTime;
            if (cooldown >= 3)
            {
                stun = false;
                atkcount = 0;
                cooldown = 0;
                navMeshAgent.speed = 8;
                Animator.SetBool("IsStun",false);
            }
        }
    }

    
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "HumanMale_Character_FREE")
        {
            if (!stun)
            {
                Animator.SetBool("IsAttack",true);
                navMeshAgent.speed = 0;
                atkcount += 1;
            }
        }
    }
    private void OnCollisionStay(Collision col)
    {
        if (col.gameObject.name == "HumanMale_Character_FREE")
        {
            if (!stun)
            {
                Animator.SetBool("IsAttack",true);
                navMeshAgent.speed = 0;
            }
        }
    }
    private void OnCollisionExit(Collision col)
    {
        if (col.gameObject.name == "HumanMale_Character_FREE")
        {
            if (!stun)
            {
                Animator.SetBool("IsAttack", false);
                Animator.SetBool("IsRunning", true);
                navMeshAgent.speed = 8;
            }
        }
    }
}
