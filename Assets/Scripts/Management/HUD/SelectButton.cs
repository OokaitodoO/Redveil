using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class SelectButton : MonoBehaviour
{
    public GameObject FirstButton;
    public EventSystem eventSystem;
    // Start is called before the first frame update
    void Start()
    {
        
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
