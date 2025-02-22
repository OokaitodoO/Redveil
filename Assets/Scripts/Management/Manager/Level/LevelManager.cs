using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LevelManager : Singleton<LevelManager>
{
    [Header("Model ref")]
    [SerializeField] private GameObject transitionPref;
    [SerializeField] private LevelsModel model;
    
    private GameObject _transition;
    
    private void Start()
    {
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!PauseSystem.IsPause)
        {
            _transition = GameObject.Find("Transition");
            if (_transition == null)
            {
                _transition = Instantiate(transitionPref);
            }   
        } 
    }

    public void ClearCurrentFloor()
    {
        StartCoroutine(DelayNextFloor());
    }

    private IEnumerator DelayNextFloor()
    {
        StartTransition();
        yield return new WaitForSeconds(1f);
        EndTransition();
        model.NextFloor();
        //Reset player position
        //Trigger roguelike cards
        //Clean floor?
    }

    private void StartTransition()
    {
        var child = _transition.transform.GetChild(0);
        child.GetComponent<Animator>().SetTrigger("Start");
    }

    private void EndTransition()
    {
        var child = _transition.transform.GetChild(0);
        child.GetComponent<Animator>().SetTrigger("End");
    }
}
