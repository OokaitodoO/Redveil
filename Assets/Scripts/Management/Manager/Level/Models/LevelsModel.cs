using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "LevelsModel", menuName = "Scriptable Objects/Level/LevelsModel")]
public class LevelsModel : ScriptableObject
{
    [SerializeField] private int _currentFloor;
    public int CurrentFloor
    {
        get { return _currentFloor;}
    }
    public int EnemyCount { get; private set;}

    [Tooltip("Sort by Level")]
    public List<LevelMonsterDataStruct> data;

    [Serializable]
    public class LevelMonsterDataStruct
    {
        public int Floor;
        public LevelMonsterData monsterData;
    }
    private void OnValidate()
    {
        _currentFloor = 1;
        
        if (data != null)
        {
            for (int i = 0; i < data.Count; i++)
            {
                data[i].Floor = i + 1;
            }
        }
    }

    public void DecreaseEnemyCount()
    {
        EnemyCount -= 1;
    }

    public void IncreaseEnemyCount()
    {
        EnemyCount += 1;
    }
    
    public void IncreaseEnemyCount(int amount)
    {
        EnemyCount += amount;
    }

    public void SetEnemyCount(int amount)
    {
        EnemyCount = amount;
    }
    
    public void ResetFloor()
    {
        _currentFloor = 0;
    }
    
    public void NextFloor()
    {
        _currentFloor += 1;
    }

    public void SetCurrentFloor(int destination)
    {
        Debug.Log($"Set floor to : {destination}");
        _currentFloor = destination;
    }

    public LevelMonsterData GetMonsterData()
    {
        if (CurrentFloor > data.Count)
        {
            //Get monster data in last data
            return data[data.Count].monsterData;
        }
        else
        {
            //Get monster in current level
            return data[CurrentFloor - 1].monsterData;
        }
    }

    public int GetCurrentFloor()
    {
        return _currentFloor;
    }
}
