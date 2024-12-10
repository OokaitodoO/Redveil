using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RogueCardController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] PlayerInputModel input;

    [Header("Cards")] 
    [SerializeField] GameObject[] cards;
    private void OnEnable()
    {
        input.DisableInput();
        EventSystem.current.SetSelectedGameObject(cards[0]);
    }
    
    public void SelectedCard()
    {
        StartCoroutine(DelayDisableGO());
    }

    private IEnumerator DelayDisableGO()
    {
        yield return new WaitForSeconds(0.125f);
        input.EnableInput();
        gameObject.SetActive(false);
    }
}
