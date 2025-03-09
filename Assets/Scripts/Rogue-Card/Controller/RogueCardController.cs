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
    [Header("Type")] 
    [SerializeField] private RogueCardSetting setting;
    public enum RogueCardSetting
    {
        Main,
        Utility
    }
    
    [Header("Models")] 
    [SerializeField] PlayerInputModel input;
    [SerializeField] private RogueCardModel model;
    [FormerlySerializedAs("levelMode")] [SerializeField] private LevelsModel levelModel;
    private List<RogueCardData> _listCardSelected = new List<RogueCardData>();

    [Header("Cards")] 
    [SerializeField] GameObject[] cards;
    public UnityEvent onSelectedCard;

    [Header("UI")] 
    [SerializeField] private GameObject effectIconCanvas;
    private void OnEnable()
    {
        switch (setting)
        {
            case RogueCardSetting.Main:
                EventSystem.current.SetSelectedGameObject(cards[0]);
                RandomCard();   
                break;
            case RogueCardSetting.Utility:
                RandomCard();
                break;
        }
        input.DisableInput();
    }

    private void Update()
    {
        // if (setting == RogueCardSetting.Main)
        // {
        //     Debug.Log($"Number of selected card : {_listCardSelected.Count}");
        //     foreach (var item in _listCardSelected)
        //     {
        //         Debug.Log($"Selected card : {item.ability.name}");
        //     }
        // }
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

    private void RandomUtility()
    {
        //Get card view
        var view = cards[0].GetComponent<RogueCardView>();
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
            //Clear list of card selected
            ClearListCardSelected();
            //Clear effect's icon
            DestroyAllEffectIcon();
            Debug.Log($"Rogue card reset");
        }
    }

    private void DestroyAllEffectIcon()
    {
        if (effectIconCanvas)
        {
            Transform[] effectIcons = effectIconCanvas.transform.Cast<Transform>().ToArray();
            foreach (var effect in effectIcons)
            {
                Destroy(effect.gameObject);
            }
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
        if (setting == RogueCardSetting.Main)
        {
            if (GUI.Button(new Rect(new Vector2(10, 90), new Vector2(250, 20)), "Reset Ability"))
            {
                DestroyAllEffectIcon();
                ClearListCardSelected();
                ResetAllRogueCardAbilityTester();
            }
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
