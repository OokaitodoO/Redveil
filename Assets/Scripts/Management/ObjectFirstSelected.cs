using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectFirstSelected : MonoBehaviour
{
    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
}
