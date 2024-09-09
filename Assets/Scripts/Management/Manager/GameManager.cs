using System;
using System.Collections;
using System.Collections.Generic;
using MalbersAnimations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;



public class GameManager : Singleton<GameManager>
{ 
    public float time;
    public int deathCount;

    private HUDManager _hudManager;

    private void Start()
    {
        if (!_hudManager)
            _hudManager = FindObjectOfType<HUDManager>();
    }

    public void Update()
    {
        if (!_hudManager) return;
        
        time = _hudManager.time;
    }

    
    public void RevicePlayer()
    {
        var player = (PlayerController)FindObjectOfType<PlayerController>();
        player.SetCurrentHealth = player.stats.MAXHEALTH;
        //set default position
    }

    public void ResetGameplay()
    {
        time = 0;
        deathCount = 0;
    }
}
