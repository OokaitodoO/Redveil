using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameAppFlowManager : MonoBehaviour
{
    protected static bool IsOptionSceneloaded;
    public EventSystem EventSystem;

    public GameObject firstButton_menu;
    public GameObject firstButton_options;

    private void Awake()
    {
        EventSystem.SetSelectedGameObject(firstButton_menu);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void UnloadScene(string sceneName)
    {
        SceneManager.UnloadSceneAsync(sceneName);
    }

    public void LoadSceneAdditive(string sceneName)
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    public void LoadOptionScene(string optionSceneName)
    {
        if (!IsOptionSceneloaded)
        {
            SceneManager.LoadScene(optionSceneName, LoadSceneMode.Additive);
            IsOptionSceneloaded = true;
            EventSystem.SetSelectedGameObject(firstButton_options);
        }
    }

    public void UnloadOptionScene(string optionSceneName)
    {
        if (IsOptionSceneloaded)
        {
            SceneManager.UnloadSceneAsync(optionSceneName);
            IsOptionSceneloaded = false;
            EventSystem.SetSelectedGameObject(firstButton_menu);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
