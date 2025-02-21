using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PauseSystem : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private PlayerInputModel input;
    
    [Header("Key")]
    [SerializeField] private InputActionReference pauseButton;

    [Header("Events")]
    [SerializeField] private UnityEvent OnPause;
    
    private bool _isPause;

    // Update is called once per frame
    void Update()
    {
        if (pauseButton.action.WasPressedThisFrame())
        {
            OnPause?.Invoke();
            ToggleTimeScale();
        }    
    }

    public void ToggleTimeScale()
    {
        if (Time.timeScale <= 0)
        {
            Time.timeScale = 1;
            _isPause = false;
        }
        else if(Time.timeScale > 0)
        {
            Time.timeScale = 0;
            _isPause = true;
        }
    }

    public bool GetIsPause()
    {
        return _isPause;
    }

    public void EnablePlayerInput()
    {
        StartCoroutine(nameof(DelayEnableInput));
    }

    private IEnumerator DelayEnableInput()
    {
        yield return new WaitForSeconds(0.2f);
        input.EnableInput();
    }
}
