using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class RogueCardController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] PlayerInputModel input;
    [SerializeField] private RogueCardModel model;

    [Header("Cards")] 
    [SerializeField] GameObject[] cards;
    public UnityEvent onSelectedCard;
    private void OnEnable()
    {
        input.DisableInput();
        RandomCard();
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

    private void RandomCard()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            var view = cards[i].GetComponent<RogueCardView>();
            view.SetData(model.GetData(Random.Range(0, model.GetDataCount())));
            for (int a = 0; a < i; a++)
            {
                var checker = cards[a].GetComponent<RogueCardView>().GetData();
                if (view.GetData() == checker)
                {
                    i--;
                    break;
                }
            }
        }
    }
    
    /*private void RandomCard()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            var view = cards[i].GetComponent<RogueCardView>();
            int numRand = Random.Range(0, cards.Length + 1);
            view.SetDescription(model.GetDescription(numRand));
            var currentDescription = view.GetDescription();
            for (int a = 0; a < i; a++)
            {
                var checkCard = cards[a].GetComponent<RogueCardView>().GetDescription();
                if (String.Compare(checkCard, currentDescription, StringComparison.Ordinal) == 1)
                {
                    i--;
                    break;
                }
            }
        }
    }*/
}
