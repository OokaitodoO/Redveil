using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RockThrow : MonoBehaviour
{
    [SerializeField] public List<GameObject> Rock;
    [SerializeField] private List<Transform> RockPos;
    [SerializeField] private Transform PlayerPos;
    public Transform LastPlayerPos;
    public bool RockThrowState = false;
    private float timer;
    public bool GetPos;
    private bool Create;
    public Boss boss;
    public RockLifeSpan LastRock;
    void Start()
    {
        PlayerPos = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (RockThrowState)
        {
            if (timer < 1 && !GetPos)
            {
                LastPlayerPos = PlayerPos;
                timer += Time.deltaTime;
            }
            else if(timer >= 1 && !GetPos)
            {
                GetPos = true;
                timer = 0;
            }

            if (!Create)
            {
                foreach (var rock in Rock)
                {
                    rock.SetActive(true);
                }

                Create = true;
            } 
            if (LastRock.DoneRock)
            {
                ResetRockThrow();
            }
        }
    }
    

    public void ResetRockThrow()
    {
        GetPos = false;
        RockThrowState = false;
        timer = 0;
        for (int i = 0; i < Rock.Count; i++)
        {
            Rock[i].transform.position = RockPos[i].transform.position;
        } 
        Create = false;
    }
}
