using UnityEngine;

[CreateAssetMenu(fileName = "AttackingData", menuName = "Scriptable Objects/Attack")]
public class AttackingData : ScriptableObject
{
    public string name;
    public AnimatorOverrideController animation;
    public float damage;
    public float staminaUsed;

    [Tooltip("Time to do damage on animation clip normalized time (0-1)")] 
    [Range(0,1)]
    public float timeToDamage;
}
