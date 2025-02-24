using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class RogueCardController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] PlayerInputModel input;
    [SerializeField] private RogueCardModel model;
    [FormerlySerializedAs("levelMode")] [SerializeField] private LevelsModel levelModel;
    private List<RogueCardData> _listCardSelected = new List<RogueCardData>();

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
            //Get card view
            var view = cards[i].GetComponent<RogueCardView>();
            //Put data to current index
            view.SetData(model.GetData(Random.Range(0, model.GetDataCount())));
            //Loop for check current card is existing (In current set)
            for (int a = 0; a < i; a++)
            {
                //In current set
                var checker = cards[a].GetComponent<RogueCardView>().GetData();
                if (view.GetData() == checker)
                {
                    i--;
                    break;
                }
            }
            //Loop for check current card is existing (In selected card list)
            for (int k=0; k<_listCardSelected.Count; k++)
            {
                //Check in list
                var checker = _listCardSelected[k];
                if (view.GetData() == checker)
                {
                    i--;
                    break;
                }
            }
        }
    }

    public void AddListCardSelected(RogueCardView data)
    {
        _listCardSelected.Add(data.GetData());
    }

    public void ClearListCardSelected()
    {
        _listCardSelected.Clear();
    }

    public void ResetAllRogueCardAbility()
    {
        //Reset ability every 5 level
        if (levelModel.GetCurrentFloor() % 5 == 1 && levelModel.GetCurrentFloor() != 1)
        {
            var resetAble = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IResetPowerUp>();
            if (resetAble.Count() != 0)
            {
                foreach (var obj in resetAble)
                {
                    obj.ResetPowerUp();
                }    
            }

            Debug.Log($"Rogue card reset");
        }
    }
    
    private void ResetAllRogueCardAbilityTester()
    {
        //Reset ability every 5 level
        var resetAble = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IResetPowerUp>();
        Debug.Log($"Reset ability : {resetAble.Count()}");
        foreach (var obj in resetAble)
        {
            obj.ResetPowerUp();
        }
    }
    
#if UNITY_EDITOR
    private void OnGUI()
    {
        if (GUI.Button(new Rect(new Vector2(10, 90), new Vector2(250, 20)), "Reset Ability"))
        {
            ClearListCardSelected();
            ResetAllRogueCardAbilityTester();
        }
    }
#endif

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
