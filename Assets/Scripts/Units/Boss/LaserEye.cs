using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserEye : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Transform BossEye;
    [SerializeField] private Transform FirstPos; 
    private Vector3 OriginFirstPos = new Vector3(0,0,5.34f);
    private Transform LastPlayerPos;
    private Vector3 ResetlaserPos;
    [SerializeField] private LineRenderer laser;
    private float speed = 1;
    [SerializeField] private float timer;
    private bool GetPos;
    private float counttime = 2;
    public bool LaserState = false;
    public Boss boss;
    void Awake()
    {
        ResetlaserPos = new Vector3(0, 0, 0);
        laser.GetComponent<LineRenderer>();
        laser.positionCount = 2;
        timer = 0;
        GetPos = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (LaserState)
        {
            if (timer < 1 && !GetPos)
            {
                LastPlayerPos = PlayerPos;
                timer += Time.deltaTime;
            }
            else if (timer < counttime && GetPos)
            {
                timer += Time.deltaTime;
                laser.SetPosition(0,BossEye.position);
                laser.SetPosition(1,FirstPos.position);
                FirstPos.localPosition += new Vector3(0,0,1);
            }
            else if (timer >= 1 && !GetPos)
            {
                GetPos = true;
                timer = 0;
            }
            else if (timer >= counttime && GetPos)
            {
                GetPos = false;
                timer = 0;
                laser.SetPosition(0,ResetlaserPos);
                laser.SetPosition(1,ResetlaserPos);
                FirstPos.localPosition = OriginFirstPos;
                boss._bossState = Boss.BossState.Idle;
                LaserState = false;
            }
        }
        
    }
}
