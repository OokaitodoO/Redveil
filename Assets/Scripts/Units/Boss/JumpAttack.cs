using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpAttack : MonoBehaviour
{
    public bool Jumpattack = false;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossPos;
    private Vector3 LastPlayerPos;
    [SerializeField] private float timer;
    [SerializeField] private float JumpTimer;
    private bool GetPos = false;
    private bool inair;
    [SerializeField] private float JumpSpeed = 2f;
    public Boss Boss;
    private bool Jumpanim;
    private Quaternion RotationTarget;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Jumpattack)
        {
                //Get player pos
                if (timer < 0.1f && !GetPos && Jumpanim)
                {
                    LastPlayerPos = PlayerPos.position;
                    timer += Time.deltaTime;
                    RotationTarget = Quaternion.LookRotation(PlayerPos.position - this.transform.position);
                    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, RotationTarget, Boss.rotatespd * Time.deltaTime);
                }
                else if (timer >= 0.1f && !GetPos)
                {
                    GetPos = true;
                    timer = 0;
                }

                if (GetPos)
                {
                    if (timer <= 0.7f && Jumpanim)
                    {
                        timer += Time.deltaTime;
                        BossPos.localPosition = Vector3.Lerp(BossPos.localPosition,new Vector3(BossPos.localPosition.x,BossPos.localPosition.y + 20f,BossPos.localPosition.z),timer * 2f);
                        inair = true;
                    }
                    else if (timer > 0.7f)
                    {
                        if (inair)
                        {
                            JumpTimer = 0;
                            inair = false;
                        }

                        JumpTimer += Time.deltaTime * JumpSpeed;
                        BossPos.localPosition = Vector3.Lerp(BossPos.localPosition, LastPlayerPos, JumpTimer);
                    }
                    if (JumpTimer > 5)
                    {
                        ResetJumpattack();
                    }

                }
            
        }

    }

    public void ResetJumpattack()
    {
        Jumpattack = false;
        JumpTimer = 0;
        timer = 0;
        GetPos = false;
        Jumpanim = false;
        Boss.Bosscooldown();
    }

    public void JumpAtkAnim()
    {
        Jumpanim = true;
    }
}
