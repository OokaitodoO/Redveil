using System;
using UnityEngine;

public class DestroyUnitTester : MonoBehaviour
{
    public MonsterHealthController Controller;

    private GameplayManager _gameplayManager;

    private void Start()
    {
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Controller.GetCurrentHealth() <= 0)
        {
            _gameplayManager.DecreaseMonsterRemaining(1);
            Destroy(gameObject);
        }
    }
}
