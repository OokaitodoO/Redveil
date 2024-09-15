using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBreakPart : MonoBehaviour
{
    public BossPart[] BossParts;

    [SerializeField] private float recoveryTime;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void Update()
    {
        foreach (BossPart part in BossParts)
        {
            if (part._state == BossPart.PartState.Broken)
            {
                
            }
        }
    }
}
