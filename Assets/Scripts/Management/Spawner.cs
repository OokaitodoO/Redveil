using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private LevelsModel levelModel;
    [SerializeField] private PlayerInputModel inputModel;
    
    [Header("Settings")] 
    [SerializeField] private float range;
    [SerializeField] private int spawnMonsterAmount;
    
    [Header("Navmesh ref")]
    [SerializeField] private NavMeshSurface navMeshSurface;

    [Header("Enemies pref")] 
    [SerializeField] private GameObject monsterPrefabs;

    [Header("Events")] 
    [SerializeField] private UnityEvent onResetFloor;

    private GameplayManager _gameplayManager;

    private int _waveCount;

    private void OnEnable()
    {
        SpawnMonster();

        if (levelModel.CurrentFloor == 0)
        {
            levelModel.SetCurrentFloor(1);
        }
    }

    private void Awake()
    {
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
    }

    private void Start()
    {
        // SpawnMonster();
        //
        // if (levelModel.CurrentFloor == 0)
        // {
        //     levelModel.SetCurrentFloor(1);
        // }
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
    /// Spawn monster
    /// </summary>
    public void SpawnMonster()
    {
        Vector3 result;
        //Spawn monster
        /*foreach (MonsterData data in levelModel.GetMonsterData().data)
        {
            for (int i = 0; i  < data.Amount; i ++)
            {
                if (RandomPoint(transform.position, range, out result))
                {
                    Instantiate(data.MonsterPrefab, result, Quaternion.identity);     
                }
            }
        }*/
        
        foreach (var data in levelModel.GetMonsterData().waves[_waveCount].data)
        {
            Debug.Log($"Spawn");
            for (int i=0; i < data.Amount; i++)
            {
                if (RandomPoint(transform.position, range, out result))
                {
                    Instantiate(data.MonsterPrefab, result, Quaternion.identity);     
                }
            }
        }
        _waveCount++;
    }

    public void CheckLeftMonsterWave(GameObject canvas)
    {
        if (gameObject.activeSelf)
        {
            Vector3 result;
            var waveData = levelModel.GetMonsterData().waves;
        
            if (_waveCount < waveData.Count)
            {
                foreach (var data in levelModel.GetMonsterData().waves[_waveCount].data)
                {
                    Debug.Log($"Spawn");
                    for (int i=0; i < data.Amount; i++)
                    {
                        if (RandomPoint(transform.position, range, out result))
                        {
                            Instantiate(data.MonsterPrefab, result, Quaternion.identity);     
                        }
                    }
                }
                _waveCount++;
            }
            else
            {
                //**Clear current floor**
                //Do every 5 floors
                if (levelModel.GetCurrentFloor() % 5 != 0)
                {
                    //Active rogue-card canvas
                    canvas.SetActive(true);
                    //Disable player input (movement)
                    inputModel.DisableInput();
                }
                else if (levelModel.GetCurrentFloor() % 5 == 0)
                {
                    onResetFloor?.Invoke();
                }
                //Reset waves counter
                _waveCount = 0;
                //Cancel player walking animation
                var player = GameObject.FindWithTag("Player");
                player.GetComponent<PlayerMovementController>().CancelWalkingAnimation();
                player.GetComponent<PlayerGunController>().CancelAiming();
                //Reset all camera state to default state
                var camStateController = GameObject.FindWithTag("CamStateController");
                camStateController.GetComponent<CameraStateController>().ResetCameraState();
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

    public void ResetWaveCount()
    {
        _waveCount = 0;
    }
}
