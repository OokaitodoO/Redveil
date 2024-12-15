using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class RogueCardController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] PlayerInputModel input;

    [Header("Cards")] 
    [SerializeField] GameObject[] cards;
    public UnityEvent onSelectedCard;
    private void OnEnable()
    {
        input.DisableInput();
        EventSystem.current.SetSelectedGameObject(cards[0]);
    }
    
    public void SelectedCard()
    {
        StartCoroutine(DelayDisableGO());
        onSelectedCard.Invoke();
    }

    private IEnumerator DelayDisableGO()
    {
        yield return new WaitForSeconds(0.125f);
        input.EnableInput();
        gameObject.SetActive(false);
    }
}
