using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Dig : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Animator Animator;
    [SerializeField] private Boss boss;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossPos;
    public bool DigState = false;
    private bool FinishDigIn;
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
                Animator.SetBool("Dig", true);
            }
            else if (IsDig)
            {
                Animator.SetBool("Dig", false);
                FinishDigIn = false;
            }
            if (FinishDigIn)
            {
                foreach (var mesh in Mesh)
                {
                    mesh.enabled = false;
                }  
            }
        }
    }

    public void DigIn()
    {
        FinishDigIn = true;
    }
}
