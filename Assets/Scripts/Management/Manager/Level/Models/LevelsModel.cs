using UnityEngine;

[CreateAssetMenu(fileName = "LevelsModel", menuName = "Scriptable Objects/LevelsModel")]
public class LevelsModel : ScriptableObject
{
    public int CurrentFloor { get; private set;}
    public int EnemyCount { get; private set;}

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
        CurrentFloor = 0;
    }
    
    public void NextFloor()
    {
        CurrentFloor += 1;
    }

    public void SetFloor(int destination)
    {
        CurrentFloor = destination;
    }
}
