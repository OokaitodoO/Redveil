using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LevelManager : Singleton<LevelManager>
{
    protected static bool IsOptionSceneloaded;

    private Animator transition;
    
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
        if(!transition) 
            transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
    }

    public void LoadScene(string sceneName)
    {
        transition.SetTrigger("Start");
        StartCoroutine(WaitTransitionScene(sceneName));
    }
    
    public void LoadScene(string sceneName, float time)
    {
        StartCoroutine(WaitTransitionScene(sceneName, time));
    }

    IEnumerator WaitTransitionScene(string name)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(name);
    }
    
    IEnumerator WaitTransitionScene(string name, float time)
    {
        yield return new WaitForSeconds(time);
        transition.SetTrigger("Start");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(name);
    }
    

    public void ExitGame()
    {
        Application.Quit();
    }
}
