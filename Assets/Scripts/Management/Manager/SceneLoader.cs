using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private GameObject transitionPref;
    [SerializeField] private PlayerInputModel input;
    /// <summary>
    /// Load single scene
    /// </summary>
    /// <param name="sceneName"></param>
    public void LoadScene(string sceneName)
    {
        input.DisableInput();
        var transition = GameObject.FindWithTag("Transition");
        if (!transition)
        {
            transition = Instantiate(transitionPref);
            transition.GetComponent<Animator>().SetTrigger("Start");
        }
        else
        {
            transition.GetComponent<Animator>().SetTrigger("Start");
        }
        StartCoroutine(WaitTransitionScene(sceneName));
    }

    /// <summary>
    /// Load scene without transition object
    /// </summary>
    /// <param name="sceneName"></param>
    public void LoadSceneWithoutTransition(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    

    public void LoadSaveScene(int slotOrder)
    {
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        if(transition)
            transition.SetTrigger("Start");
        GameManager.Instance.playerName = PlayerPrefs.GetString("SavedSlot"+slotOrder+"_Name");
        StartCoroutine(WaitTransitionScene("DemoScene"));
    }
    
    IEnumerator WaitTransitionScene(string name)
    {
        yield return new WaitForSeconds(1f);
        input.EnableInput();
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
