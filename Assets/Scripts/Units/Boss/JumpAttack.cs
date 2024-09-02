using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpAttack : MonoBehaviour
{
    public bool Jumpattack = false;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossPos;
    [SerializeField] private Vector3 JumpPos;
    private Vector3 LastPlayerPos;
    [SerializeField] private float timer;
    [SerializeField] private float JumpTimer;
    private bool GetPos = false;
    [SerializeField] private float heightIncrease = 5f;
    private bool inair;
    private float TimeWaitanim = 0.25f;
    private float TimerWait;
    [SerializeField] private float JumpSpeed = 2f;
    public Boss Boss;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
        TimerWait = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Jumpattack)
        {
            if (TimerWait <= TimeWaitanim)
            {
                TimerWait += Time.deltaTime;
            }
            else if (TimerWait > TimeWaitanim)
            {
                TimerWait = 1;
                //Get player pos
                if (timer < 1 && !GetPos)
                {
                    LastPlayerPos = PlayerPos.position;
                    timer += Time.deltaTime;
                }
                else if (timer >= 1 && !GetPos)
                {
                    GetPos = true;
                    timer = 0;
                }

                if (GetPos)
                {
                    if (timer <= 1)
                    {
                        timer += Time.deltaTime;
                        JumpPos = new Vector3(BossPos.position.x, BossPos.position.y + heightIncrease);
                    }
                    else if (timer > 1 && timer <= 1.15f)
                    {
                        timer += Time.deltaTime;
                        JumpTimer += Time.deltaTime * JumpSpeed;
                        BossPos.position = Vector3.Lerp(BossPos.position, JumpPos, JumpTimer);
                        inair = true;
                    }
                    else if (timer > 1.15f)
                    {
                        if (inair)
                        {
                            JumpTimer = 0;
                            inair = false;
                        }

                        JumpTimer += Time.deltaTime * JumpSpeed;
                        BossPos.position = Vector3.Lerp(JumpPos, LastPlayerPos, JumpTimer);
                    }
                    else if (JumpTimer > 5)
                    {
                        ResetJumpattack();
                    }

                }
            }
            
        }

    }

    public void ResetJumpattack()
    {
        Jumpattack = false;
        JumpTimer = 0;
        TimerWait = 0;
        timer = 0;
    }
}
