using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    /// <summary>
    /// Load single scene
    /// </summary>
    /// <param name="sceneName"></param>
    public void LoadScene(string sceneName)
    {
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        if(transition)
            transition.SetTrigger("Start");
        StartCoroutine(WaitTransitionScene(sceneName));
    }

    public void LoadSaveScene(string sceneName)
    {
        var data = GetComponent<SaveSlotPlayer>().existSave;
        if (data)
        {
            //Warning answer to override save (Y/N)
            Debug.Log($"This slot already has save. Do you want to override?");
        }
        else if (!data)
        {
            LoadSaveScene(sceneName);
        }
    }
    
    IEnumerator WaitTransitionScene(string name)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(name);
    }
    
    IEnumerator WaitTransitionQuitGame()
    {
        yield return new WaitForSeconds(1f);
        Application.Quit();
    }

    public void ResetGameManager()
    {
        var gameManager = FindObjectOfType<GameManager>();
        gameManager.ResetGameplay();
    }

    public void ExitProgram()
    {
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        if(transition)
            transition.SetTrigger("Start");
        StartCoroutine(nameof(WaitTransitionQuitGame));
    }
}
