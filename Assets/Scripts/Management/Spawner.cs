using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private float range;
    
    [Header("Navmesh ref")]
    [SerializeField] private NavMeshSurface navMeshSurface;

    [Header("Enemies pref")] 
    [SerializeField] private GameObject monsterPrefabs;
    private void Update()
    {
        TestSpawner();
    }

    private void TestSpawner()
    {
        
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Vector3 result;
            if (RandomPoint(transform.position, range, out result))
            {
                Instantiate(monsterPrefabs, result, Quaternion.identity);
                Debug.Log($"Spawned");
            }
        }
    }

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
