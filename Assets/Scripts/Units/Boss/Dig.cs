using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class Dig : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Animator Animator;
    [FormerlySerializedAs("boss")] [SerializeField] private BossLegacy bossLegacy;
    [SerializeField] private NavMeshAgent navMeshAgent;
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

    // Update is called once per frame
    void Update()
    {
        if (DigState)
        {
            Wavemesh.enabled = false;
            if (!IsDig)
            {
                Animator.SetInteger("Dig", 1);
            }
            else if (IsDig)
            {
                if (timer < 2)
                {
                    Animator.SetInteger("Dig", 0);
                    BossPos.position = Vector3.Lerp(BossPos.position,PlayerPos.position,timer);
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
        Wavemesh.enabled = true;
        FinishDigIn = false;
        FinishDigOut = false;
        IsDig = false;
        timer = 0;
        bossLegacy.Bosscooldown();
    }
}
