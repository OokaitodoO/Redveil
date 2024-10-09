using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        if(transition)
            transition.SetTrigger("Start");
        StartCoroutine(WaitTransitionScene(sceneName));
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
