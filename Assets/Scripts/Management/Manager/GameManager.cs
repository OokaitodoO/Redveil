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
    public float time;
    public int deathCount;

    private HUDManager _hudManager;

    private PlayerController _player;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "DemoScene")
        {
            
        }
    }

    private void Start()
    {
        if (!_hudManager)
            _hudManager = FindObjectOfType<HUDManager>();

        if (!_player)
        {
            _player = (PlayerController)FindObjectOfType(typeof(PlayerController));
            if (!_player)
            {
                return;
            }
        }
            
    }

    public void Update()
    {
        //trigger all IReset object to reset.
        if (!_player.IsAlive)
        {
            //Reset objects
            /*var resetObject = FindObjectsByType(typeof(IReset), FindObjectsSortMode.None);
            foreach (var reseter in resetObject)
            {
                var gameObject = reseter.GameObject();
                if(gameObject.TryGetComponent(out IReset reset))
                    reset.Reset();
            }    */
            var boss = FindObjectOfType<Boss>(); boss.Reset();
            var bossParts = FindObjectsByType<BossPart>(FindObjectsSortMode.None);
            foreach (var part in bossParts)
            {
                part.Reset();
            }
            var player = FindObjectOfType<PlayerStats>(); player.Reset();
            
            //Player transition
            var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
            transition.SetTrigger("Start");
        
            StartCoroutine(EndTransition());
        }
        
        //Get hud manager (time recorded)
        if (!_hudManager) return;
        time = _hudManager.time;
    }

    public void ResetGameplay()
    {
        time = 0;
        deathCount = 0;
    }

    IEnumerator EndTransition()
    {
        yield return new WaitForSeconds(2f);
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        transition.SetTrigger("End");
    }
}
