using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private float range;
    [SerializeField] private int spawnMonsterAmount;
    
    [Header("Navmesh ref")]
    [SerializeField] private NavMeshSurface navMeshSurface;

    [Header("Enemies pref")] 
    [SerializeField] private GameObject monsterPrefabs;

    private GameplayManager _gameplayManager;

    private void Awake()
    {
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
    }

    private void Start()
    {
        TestSpawner();
    }

    private void Update()
    {
        //For testing spawn system
#if UNITY_EDITOR
        TestSpawnerWithKeyboard();
#endif
    }
    
    /// <summary>
    /// Use keyboard(F1) to test spawn system
    /// </summary>
    private void TestSpawnerWithKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Vector3 result;
            if (RandomPoint(transform.position, range, out result))
            {
                Instantiate(monsterPrefabs, result, Quaternion.identity);
            }
        }
    }
    
    /// <summary>
    /// Spawn unit tester
    /// </summary>
    public void TestSpawner()
    {
        for (int a = 0; a < spawnMonsterAmount; a++)
        {
            Vector3 result;
            if (RandomPoint(transform.position, range, out result))
            {
            
                Instantiate(monsterPrefabs, result, Quaternion.identity);
                //_gameplayManager.AddMonsterRemaining(1);
            }
        }
        
    }
    
    /// <summary>
    /// Spawn unit tester with delay time
    /// </summary>
    public void TestSpawner(float delay)
    {
        Vector3 result;
        if (RandomPoint(transform.position, range, out result))
        {
            Instantiate(monsterPrefabs, result, Quaternion.identity);
            _gameplayManager.AddMonsterRemaining(1);
        }
    }

    /// <summary>
    /// Logic used to random point in circle implement in vector3 for game world space.
    /// </summary>
    /// <param name="center">Center of circle</param>
    /// <param name="range">Radius</param>
    /// <param name="result">Return possible position from random point on navmesh surface</param>
    /// <returns></returns>
    private bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint =  center + new Vector3(Random.insideUnitCircle.x, 0, Random.insideUnitCircle.y) * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        else
        {
            result = Vector3.zero;
            return false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
