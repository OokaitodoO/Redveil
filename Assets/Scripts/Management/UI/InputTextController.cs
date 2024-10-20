using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class InputTextController : MonoBehaviour
{
    public EventSystem eventSystem;

    public InputActionReference positive;
    public InputActionReference negative;
    public InputActionReference apply;
    public InputActionReference move;

    public GameObject prefabSFX;

    [Header("Keyboard panel")] 
    public GameObject keyboardPanel;
    public GameObject firstKeySelect;
    public GameObject applyButton;
    
    private TMP_InputField _inputField;
    private bool _isMove;

    private void Start()
    {
        _inputField = GetComponent<TMP_InputField>();
        keyboardPanel.SetActive(false);
    }

    void Update()
    {
        if (keyboardPanel.activeInHierarchy)
        {
            Debug.Log($"Keyboard active");
            if (apply.action.triggered)
            {
                Debug.Log($"Apply!");
                //Close keyboard panel
                keyboardPanel.SetActive(false);
                _inputField.DeactivateInputField(true);
                eventSystem.SetSelectedGameObject(applyButton);
            }
            else if (negative.action.triggered)
            {
                //Delete alphabet
                Debug.Log($"Delete");
                DeleteCharacter();
            }
        }
        
        if (eventSystem.currentSelectedGameObject == this.gameObject)
        {
            //Open keybaord
            _inputField.DeactivateInputField(true);
            eventSystem.SetSelectedGameObject(firstKeySelect);
            keyboardPanel.SetActive(true);

            var anim = keyboardPanel.GetComponent<Animator>();
            anim.Play("Start");
        }
        
        
    }

    private void DeleteCharacter()
    {
        string text = _inputField.text;

        if (text.Length > 0)
        {
            text = text.Substring(0, text.Length - 1);
            _inputField.text = text;
        }
    }

    public void SetPlayerName()
    {
        GameManager.Instance.playerName = _inputField.text;
    }

    public void SpawnSound()
    {
        Instantiate(prefabSFX);
    }
}
