using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        StartCoroutine(WaitTransitionScene(sceneName));
    }
    
    IEnumerator WaitTransitionScene(string name)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(name);
    }

    public void ResetGameManager()
    {
        var gameManager = FindObjectOfType<GameManager>();
        gameManager.ResetGameplay();
    }
}
