using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RogueCardView : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private RogueCardData data;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private RectTransform buffIconDisplay;

    private Button _buttonCard;
    private Image _imageCard;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _buttonCard = GetComponent<Button>();
        _imageCard = GetComponent<Image>();
    }

    public void SetData(RogueCardData data)
    {
        this.data = data;
        _imageCard.sprite = data.cardDefualt;
        
        SpriteState state = _buttonCard.spriteState;
        state.selectedSprite = data.cardSelect;
        _buttonCard.spriteState = state;

        //SetCardText(data.title.ToString(), data.description);
    }

    public void SetCardText(string title, string description)
    {
        this.description.SetText(description);
        this.title.SetText(title);
    }

    public void SetDescription(string text)
    {
        description.SetText(text);
    }

    public string GetDescription()
    {
        return description.text;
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

    public void OnSelect(BaseEventData eventData)
    {
        
    }

    public void OnDeselect(BaseEventData eventData)
    {
        
    }
}
