using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneEvents", menuName = "Scriptable Objects/Manager/SceneEvents")]
public class SceneEvents : ScriptableObject
{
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
