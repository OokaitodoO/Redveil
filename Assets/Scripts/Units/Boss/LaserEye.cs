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
    private bool LaserAnimReady;
    public bool LaserReady
    {
        get
        {
            return LaserAnimReady;
        }
    }
    public bool AbleDamage { get; private set; }
    public Boss boss;
    void Awake()
    {
        ResetlaserPos = new Vector3(0, 0, 0);
        laser.GetComponent<LineRenderer>();
        laser.positionCount = 2;
        timer = 0;
        GetPos = false;
        PlayerPos = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (LaserState && LaserAnimReady)
        {
            if (timer < 0.5f && !GetPos)
            {
                LastPlayerPos = PlayerPos;
                timer += Time.deltaTime;
            }
            else if (timer >= 0.5f && !GetPos)
            {
                GetPos = true;
                timer = 0;
            }
            if (timer < counttime && GetPos && LaserAnimReady)
            {
                AbleDamage = true;
                timer += Time.deltaTime;
                boss.RotateToPlayer();
                laser.SetPosition(0,BossEye.position);
                laser.SetPosition(1,FirstPos.position);
                FirstPos.localPosition += new Vector3(0,0,2);
            }
            else if (timer >= counttime && GetPos && LaserAnimReady)
            {
                laser.SetPosition(0,ResetlaserPos);
                laser.SetPosition(1,ResetlaserPos);
                FirstPos.localPosition = OriginFirstPos;
                LaserState = false;
                LaserAnimReady = false;
                GetPos = false;
                AbleDamage = false;
                timer = 0;
            }
        }
        
    }

    public void LaserAnimready()
    {
        LaserAnimReady = true;
    }

    
}
