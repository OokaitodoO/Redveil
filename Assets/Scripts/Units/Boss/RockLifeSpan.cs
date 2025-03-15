using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockLifeSpan : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private float TimeToGo;
    private Transform Self;
    private float timer;
    private float Skilltimer;
    public RockThrow RockThrow;
    public bool DoneRock;
    

    private void OnEnable()
    {
        
    }

    void Start()
    {
        Self = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (RockThrow.GetPos && RockThrow.RockThrowState)
        {
            if (RockThrow.GetPos)
            {
                timer += Time.deltaTime;
                if (TimeToGo <= timer)
                {
                    Skilltimer += Time.deltaTime * 0.25f;
                    Self.position = Vector3.Slerp(Self.position, RockThrow.LastPlayerPos.position, Skilltimer);
                }
            }
        } 
        if (DoneRock)
        {
            gameObject.SetActive(false);
            Skilltimer = 0;
            timer = 0;
            DoneRock = false;
        }
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DoneRock = true;
        }
        else
        {
            DoneRock = true;
        }
        
    }
}
