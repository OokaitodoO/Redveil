using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;



public class GameManager : Singleton<GameManager>
{
    public float CurrentLevelTime;
    public int CurrentLevel;
    
    [Header("Scenes game")]
    [SerializeField] private SceneAsset gameplayScene;
    
    private void Update()
    {
        //check if start boss fight, also start timer 
    }

    public void GoGameplayScene()
    {
        SceneManager.LoadScene(gameplayScene.name);
    }

    public void GoExit()
    {
        //exit game here
        Application.Quit();
    }
}
