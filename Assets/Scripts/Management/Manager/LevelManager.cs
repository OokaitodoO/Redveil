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

    IEnumerator WaitTransitionScene(string name)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(name);
    }
    

    public void ExitGame()
    {
        Application.Quit();
    }
}
