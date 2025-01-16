using UnityEngine;

[CreateAssetMenu(fileName = "RogueCardData", menuName = "Scriptable Objects/Rogue-Card/RogueCardData")]
public class RogueCardData : ScriptableObject
{
    public RogueCardType title;
    public string description;
    public RogueCardAbility ability;
}
