using UnityEngine;

public class BreakAromorAbility : MonoBehaviour
{
    private float _percents;

    public void SetPercents(float value)
    {
        _percents = value;
    }

    public float GetDamage(float baseDamage)
    {
        return (_percents / 100) * baseDamage;
    }
}
