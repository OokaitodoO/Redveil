using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RogueCardModel", menuName = "Scriptable Objects/Rogue-Card/RogueCardModel")]
public class RogueCardModel : ScriptableObject
{
    [SerializeField] private List<RogueCardData> data;

    public string GetDescription(int index)
    {
        return data[index].description;
    }

    public RogueCardData GetData(int index)
    {
        return data[index];
    }

    public int GetDataCount()
    {
        return data.Count;
    }
}
