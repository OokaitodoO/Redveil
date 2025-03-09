using TMPro;
using UnityEngine;

public class RogueCardView : MonoBehaviour
{
    [SerializeField] private RogueCardData data;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private RectTransform buffIconDisplay;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetData(RogueCardData data)
    {
        this.data = data;
        SetCardText(data.title.ToString(), data.description);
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
}
