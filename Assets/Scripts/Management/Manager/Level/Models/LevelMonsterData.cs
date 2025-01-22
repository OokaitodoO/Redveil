using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelMonsterData", menuName = "Scriptable Objects/Level/LevelMonsterData")]
public class LevelMonsterData : ScriptableObject
{
    [HideInInspector] public List<MonsterData> data;
    public List<MonsterWave> waves;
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

[Serializable]
public class MonsterWave
{
    public List<MonsterData> data;
}
