using UnityEngine;

[CreateAssetMenu(fileName = "MonsterShieldModel", menuName = "Scriptable Objects/Monster/MonsterShieldModel")]
public class MonsterShieldModel : ScriptableObject
{
    [SerializeField] private float armorHP;

    public float GetArmorHP()
    {
        return armorHP;
    }
}
