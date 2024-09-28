using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class Dig : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Animator Animator;
    [SerializeField] private Boss boss;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossPos;
    public bool DigState = false;
    private bool FinishDigIn;
    private bool FinishDigOut;
    private float timer;
    private bool IsDig;
    [SerializeField] private List<SkinnedMeshRenderer> Mesh;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (DigState)
        {
            if (!IsDig)
            {
                Animator.SetInteger("Dig", 1);
            }
            else if (IsDig)
            {
                if (timer < 2)
                {
                    Animator.SetInteger("Dig", 0);
                    navMeshAgent.speed = 10f;
                    FinishDigIn = false;
                    timer += Time.deltaTime;
                }
                else if (timer >= 2)
                {
                    Animator.SetInteger("Dig", 2);
                    if (FinishDigOut)
                    {
                        foreach (var mesh in Mesh)
                        {
                            mesh.enabled = true;
                        }
                    }
                    navMeshAgent.speed = boss.bossMaxspeed;
                }
            }
            if (FinishDigIn)
            {
                foreach (var mesh in Mesh)
                {
                    mesh.enabled = false;
                }

                IsDig = true;
            }
        }
    }

    public void DigIn()
    {
        FinishDigIn = true;
    }

    public void DigOut()
    {
        FinishDigOut = true;
    }

    public void ResetStateDig()
    {
        FinishDigIn = false;
        FinishDigOut = false;
        IsDig = false;
        timer = 0;
        boss.Bosscooldown();
    }
}
