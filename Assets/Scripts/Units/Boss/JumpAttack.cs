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
    [SerializeField] private float JumpSpeed;
    private bool GetPos = false;
    [SerializeField] private float heightIncrease = 5f;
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
                    BossPos.position += new Vector3(0,timer * heightIncrease);
                }

            }
            
        }

    }
}
