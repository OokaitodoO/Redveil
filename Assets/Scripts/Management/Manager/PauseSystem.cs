using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PauseSystem : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private PlayerInputModel input;

    [Header("Button")] [SerializeField] private GameObject resumeButton;
    
    [Header("Key")]
    [SerializeField] private InputActionReference pauseButton;

    [Header("Events")]
    [SerializeField] private UnityEvent OnPause;
    [SerializeField] private UnityEvent IsPuasing;
    
    public static bool IsPause;
    public static bool OnSetting;

    private void Start()
    {
        OnSetting = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!EventSystem.current.currentSelectedGameObject && IsPause && !OnSetting)
        {
            EventSystem.current.SetSelectedGameObject(resumeButton);
        }
        if (pauseButton.action.WasPressedThisFrame())
        {
            if (!IsPause)
            {
                OnPause?.Invoke();
                ToggleTimeScale();    
            }
            else
            {
                IsPuasing?.Invoke();
                ToggleTimeScale();  
            }
        }    
    }

    public void ToggleTimeScale()
    {
        if (Time.timeScale <= 0)
        {
            Time.timeScale = 1;
            IsPause = false;
        }
        else if(Time.timeScale > 0)
        {
            Time.timeScale = 0;
            IsPause = true;
        }
    }

    public bool GetIsPause()
    {
        return IsPause;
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
