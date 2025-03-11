using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class TriggerStartBossFight : MonoBehaviour
{
    public GameObject Door;

    private BossLegacy _bossLegacy;

    public UnityEvent OnPlayerCollision;

    public bool IsTimerStart
    {
        get;
        set;
    }

    public float TimeRecord
    {
        get;
        private set;
    }
    
    private void Awake()
    {
        Door.SetActive(false);
    }

    private void Start()
    {
        if (!_bossLegacy)
        {
            _bossLegacy = FindObjectOfType<BossLegacy>();
        }
    }

    private void Update()
    {
        if (_bossLegacy.IsAlive)
        {
            if (!IsTimerStart)
            {
                return;
            }

            TimeRecord += Time.deltaTime;
        }
        else
        {
            IsTimerStart = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        OnPlayerCollision.Invoke();
        // Door.SetActive(true);
        // IsTimerStart = true;
        // GetComponent<BoxCollider>().enabled = false;
    }

    public void StartTimer()
    {
        if(!IsTimerStart)
            IsTimerStart = true;
    }

    public void ResetCollider()
    {
        OnPlayerCollision.Invoke();
    }
}
