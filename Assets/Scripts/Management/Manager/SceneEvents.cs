using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneEvents", menuName = "Scriptable Objects/Manager/SceneEvents")]
public class SceneEvents : ScriptableObject
{
    /// <summary>
    /// 
    /// </summary>
    public void PlayerDead()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }
    
    /// <summary>
    /// Change scene by scene name
    /// </summary>
    /// <param name="name">Scene's name</param>
    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    /// <summary>
    /// Add the new scene on the current scene
    /// </summary>
    /// <param name="name">Scene's name</param>
    public void LoadAdditiveScene(string name)
    {
        SceneManager.LoadScene(name, LoadSceneMode.Additive);
        if (name == "Setting_Additive")
        {
            PauseSystem.OnSetting = true;
        }
    }

    /// <summary>
    /// Use to close or destroy the additive scene
    /// </summary>
    /// <param name="name">Scene's name</param>
    public void CloseAdditiveScene(string name)
    {
        SceneManager.UnloadSceneAsync(name, UnloadSceneOptions.None);
        if (name == "Setting_Additive")
        {
            PauseSystem.OnSetting = false;
        }
    }

    /// <summary>
    /// Use to resume gameplay when is pausing
    /// </summary>
    /// <param name="pauseSystem">The gameobject is attached PauseSystem script</param>
    public void ResumeGameplay(PauseSystem pauseSystem)
    {
        pauseSystem.ToggleTimeScale();
    }

    /// <summary>
    /// Use to quit the game to desktop. (If on the editor could be stop playing)
    /// </summary>
    public void ExitGame()
    {
        #if UNITY_STANDALONE
            Application.Quit();
        #endif
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    
}
