using UnityEngine;

[CreateAssetMenu(fileName = "MonsterHealthModels", menuName = "Scriptable Objects/Monster/MonsterHealthModels")]
public class MonsterHealthModel : ScriptableObject
{
    [SerializeField] private float maxHealth;
    
    /// <summary>
    /// Use to get max health value
    /// </summary>
    /// <returns>max health value</returns>
    public float GetMaxHealth()
    {
        return maxHealth;
    }

    /// <summary>
    /// Use to get alive status
    /// </summary>
    /// <param name="currentHealth">Current monster health</param>
    /// <returns><b>True</b> if current health more than 0, <b>False</b> if current health less than or equal 0</returns>
    public bool IsAlive(float currentHealth)
    {
        if (currentHealth <= 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
