using System;
using UnityEngine;

public class DestroyUnitTester : MonoBehaviour
{
    public MonsterHealthController Controller;

    private GameplayManager _gameplayManager;

    private bool Die;

    private void Start()
    {
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Controller.GetCurrentHealth() <= 0)
        {
            if (Die)
            {
                _gameplayManager.DecreaseMonsterRemaining(1);
                Destroy(gameObject);
            }
        }
    }

    public void AnimationEnd()
    {
        Die = true;
    }
}
