using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameplayManager : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private LevelsModel level;
    
    [Header("Monster info")] 
    [SerializeField] private int monsterRemaining;
    [SerializeField] private Spawner spawner;

    [Header("Rogue card")] 
    [SerializeField] private GameObject rogueCardCanvas;

    [Header("Event actions")] 
    public UnityEvent OnClearFloor;
    public UnityEvent OnEnterNextFloor;
    public UnityEvent OnPlayerDead;
    public UnityEvent OnLastLevel;

    private void OnEnable()
    {
        // level.ResetFloor();
        // level.SetCurrentFloor(1);
    }
    
    private void Start()
    {
        CallResetPositionObject();
    }

    private void FixedUpdate()
    {
        if (level.GetCurrentFloor() > 15)
        {
            OnLastLevel?.Invoke();
        }
    }

    /// <summary>
    /// Use to add monster remaining amount in the scene.
    /// </summary>
    /// <param name="amount">number of monster</param>
    public void AddMonsterRemaining(int amount)
    {
        monsterRemaining += amount;
    }

    /// <summary>
    /// Use to decrease monster remaining amount in the scene.
    /// </summary>
    /// <param name="amount">number of monster</param>
    public void DecreaseMonsterRemaining(int amount)
    {
        monsterRemaining -= amount;
        if (monsterRemaining <= 0)
        {
            //reset player pos.
            // CallResetPositionObject();
            //Open rogue-card.
            //Invoke(nameof(CallOpenRogueCard), 1.5f);
            //Invoke clear floor event
            OnClearFloor.Invoke();
        }
    }

    /// <summary>
    /// Use to call all object who have ResetPosition component to reset position.
    /// </summary>
    private void CallResetPositionObject()
    {
        ResetPosition[] resetPositionObjects = GameObject.FindObjectsByType<ResetPosition>(FindObjectsSortMode.None);
        foreach (var go in resetPositionObjects)
        {
            go.ResetPos();
        }

        //Reset player camera
        var cam = GameObject.FindAnyObjectByType<CameraNormal>();
        cam.RecenterCamera();
    }

    private void CallOpenRogueCard()
    {
        rogueCardCanvas.SetActive(true);    
    }

    public void GoNextFloor()
    {
        //Reset position gameobject attached reset position component.
        CallResetPositionObject();
        //Respawn monster
        spawner.SpawnMonster();
        //Invoke unity event when enter new floor
        OnEnterNextFloor.Invoke();
    }
    
    public void GoNextFloor(float delay)
    {
        StartCoroutine(DelayNextFloor(delay));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="delay"></param>
    /// <returns></returns>
    private IEnumerator DelayNextFloor(float delay)
    {
        OnEnterNextFloor.Invoke();
        yield return new WaitForSeconds(delay);
        CallResetPositionObject();
        spawner.SpawnMonster();
    }

    public void PlayerDead()
    {
        OnPlayerDead?.Invoke();
    }
    
}
