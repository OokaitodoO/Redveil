using UnityEngine;

[CreateAssetMenu(fileName = "MonsterAttack", menuName = "Scriptable Objects/Monster/MonsterAttack")]
public class MonsterAttackModel : ScriptableObject
{
    [SerializeField] private float damage;

    public float GetDamage()
    {
        return damage;
    }
}
