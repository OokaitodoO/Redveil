using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelMonsterData", menuName = "Scriptable Objects/Level/LevelMonsterData")]
public class LevelMonsterData : ScriptableObject
{
    public List<MonsterData> data;
}

[Serializable]
public class MonsterData
{
    [SerializeField] private int amount;

    public int Amount
    {
        get
        {
            return amount;
        }
    }

    [SerializeField] private GameObject monsterPrefab;

    public GameObject MonsterPrefab
    {
        get
        {
            return monsterPrefab;
        }
    }
}
