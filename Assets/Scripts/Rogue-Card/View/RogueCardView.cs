using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RogueCardView : MonoBehaviour
{
    [SerializeField] private RogueCardData data;
    [SerializeField] private RectTransform buffIconDisplay;

    [SerializeField] private Button _buttonCard;
    [SerializeField] private Image _imageCard;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _buttonCard = GetComponent<Button>();
    }

    public void SetData(RogueCardData data)
    {
        this.data = data;
        _imageCard.sprite = data.cardDefualt;
        
        if (_buttonCard)
        {
            SpriteState state = _buttonCard.spriteState;
            state.selectedSprite = this.data.cardSelect;
            _buttonCard.spriteState = state;    
        }
        else
        {
            Debug.LogWarning($"Not found button component");
        }

        //SetCardText(data.title.ToString(), data.description);
    }

    public RogueCardData GetData()
    {
        return data;
    }

    public void TakeCard()
    {
        //Perform ability
        data.ability.PowerUp();
        if (data.iconPref)
        {
            //Instantiate the effect's icon
            Instantiate(data.iconPref, buffIconDisplay);
        }
    }
}
