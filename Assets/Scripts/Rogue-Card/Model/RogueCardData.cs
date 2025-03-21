using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "RogueCardData", menuName = "Scriptable Objects/Rogue-Card/RogueCardData")]
public class RogueCardData : ScriptableObject
{
    public RogueCardType title;
    public string description;
    public RogueCardAbility ability;
    [FormerlySerializedAs("card")] public Sprite cardDefualt;
    public Sprite cardSelect;
    public GameObject iconPref;
}
