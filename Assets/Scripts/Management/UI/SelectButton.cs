using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class SelectButton : MonoBehaviour
{
    public GameObject FirstButton;
    private EventSystem eventSystem;

    private void OnEnable()
    {
        eventSystem = EventSystem.current;
    }

    // Start is called before the first frame update
    void Start()
    {
        eventSystem.SetSelectedGameObject(FirstButton);
    }

    // Update is called once per frame
    void Update()
    {
        if (!eventSystem.currentSelectedGameObject)
        {
            eventSystem.SetSelectedGameObject(FirstButton);
        }
        else
        {
            return;
        }
    }
}
