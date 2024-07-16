using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : Singleton<GameManager>
{
    public float CurrentLevelTime;
    public int CurrentLevel;
    
    private void Update()
    {
        //check if start boss fight, also start timer 
    }

    public void StartTimer()
    {
        CurrentLevelTime += Time.deltaTime;
    }

    public void StopTimer()
    {
        
    }
}
