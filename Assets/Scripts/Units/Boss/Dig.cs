using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class Dig : MonoBehaviour
{
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossPos;
    [SerializeField] private MeshRenderer Wavemesh;
    public bool DigState = false;
    private bool FinishDigIn;
    private bool FinishDigOut;
    private float timer;
    private bool IsDig;
    [SerializeField] private List<SkinnedMeshRenderer> Mesh;
    void Start()
    {
        PlayerPos = GameObject.FindWithTag("Player").transform;
    }
    
    void Update()
    {
        if (DigState)
        {
            Wavemesh.enabled = false;
            if (FinishDigIn)
            {
                foreach (var mesh in Mesh)
                {
                    mesh.enabled = false;
                }
                IsDig = true;
            }
            if (IsDig)
            {
                if (timer < 2)
                {
                    BossPos.position = Vector3.Lerp(BossPos.position,PlayerPos.position,timer);
                    FinishDigIn = false;
                    timer += Time.deltaTime;
                }
                else if (timer >= 2)
                {
                    if (!FinishDigOut)
                    {
                        Animator.SetTrigger("DigOut");
                    }
                    else if (FinishDigOut)
                    {
                        foreach (var mesh in Mesh)
                        {
                            mesh.enabled = true;
                        }
                    }
                }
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
        Wavemesh.enabled = true;
        FinishDigIn = false;
        FinishDigOut = false;
        IsDig = false;
        timer = 0;
        DigState = false;
    }
}
