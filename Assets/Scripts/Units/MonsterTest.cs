using UnityEngine;

public class MonsterTest : MonoBehaviour, IDamagable
{
    public void TakeDamage(float damage)
    {
        Debug.Log($"Damage : {damage}");
    }
}
