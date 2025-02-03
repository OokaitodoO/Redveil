using UnityEngine;

public class LifeStealAbility : MonoBehaviour
{
    //Pure percents
    private float _lifeStealPercents;
    
    public void LifeSteal()
    {
        var playerHealth = GetComponent<PlayerHealthController>();
        var healAmount = (_lifeStealPercents / 100) * playerHealth.model.MAXHP;
        Debug.Log($"HealAmount : {healAmount}");
        playerHealth.model.IncreaseHP(healAmount);
        playerHealth.NotifyObserver();
    }

    public void SetPercents(float value)
    {
        _lifeStealPercents = value;
    }
}
