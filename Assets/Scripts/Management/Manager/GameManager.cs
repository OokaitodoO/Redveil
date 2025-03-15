using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;



public class GameManager : Singleton<GameManager>
{ 
    [Header("User data")]
    public float time;
    public int deathCount;
    public string playerName;

    private HUDManager _hudManager;
    private PlayerMovementController _playerMovement;


    [Tooltip("Use to lock cursor state")]
    public bool lockCursor;

    public delegate void ResetGamePlay();
    public static ResetGamePlay OnGamePlayReset;

    [Header("Save system")] 
    //Save user
    public int saveSlotOrder;
    //Save leaderboard data
    public Dictionary<string, List<LBDataBase>> LeaderBoardDataBase = new Dictionary<string, List<LBDataBase>>();
    private List<LBDataBase> _boardDataBase = new List<LBDataBase>(4); 
    
    [Serializable]
    public class LBDataBase
    {
        public string name;
        public float time;
        public int death;
        public LBDataBase(string name, float time, int death)
        {
            this.name = name;
            this.time = time;
            this.death = death;
        }
    }
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
        // OnGamePlayReset += ResetPlay;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
        // OnGamePlayReset -= ResetPlay;
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //Do when scene changed
        if (scene.name == "DemoScene")
        {
            if (!_hudManager)
            {
                _hudManager = FindObjectOfType<HUDManager>();
            }
            if (!_playerMovement)
            {
                _playerMovement = (PlayerMovementController)FindObjectOfType(typeof(PlayerMovementController));
                if (!_playerMovement)
                {
                    return;
                }
            }
            var navMesh = FindObjectOfType<NavMeshSurface>().gameObject;
            navMesh.SetActive(false);
        }
        
        //Complete objective gameplay
        if (scene.name == "OverScene")
        {
            TextMeshProUGUI timeText = GameObject.FindWithTag("TimeText").GetComponent<TextMeshProUGUI>();
            timeText.SetText($"Time : {(int)(time / 3600)} : {(int)((time % 3600) / 60)} : {(int)((time % 3600) % 60)}");
            TextMeshProUGUI deathText = GameObject.FindWithTag("DeathCount").GetComponent<TextMeshProUGUI>();
            deathText.SetText($"Death : {deathCount}");
            
            SaveManager.Instance.AddMemberLeaderboard(new LBDataBase(playerName, time, deathCount));
            SaveManager.Instance.SaveLeaderBoardData();
        }
    }

    private void CalculateLeaderBoard(LBDataBase dataBase)
    {
        //add data
        _boardDataBase.Add(dataBase);
        _boardDataBase.Sort((a, b) => a.time.CompareTo(b.time));
    }

    private void Start()
    {
        //Lock cursor
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (!lockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        if (!_hudManager)
            _hudManager = FindObjectOfType<HUDManager>();

        if (!_playerMovement)
        {
            _playerMovement = (PlayerMovementController)FindObjectOfType(typeof(PlayerMovementController));
            if (!_playerMovement)
            {
                return;
            }
        }
        
        // var navMesh = FindObjectOfType<NavMeshSurface>().gameObject;
        var navMesh = GameObject.FindWithTag("BossNavMesh");
        navMesh.SetActive(false);

        var boss = FindObjectOfType<BossLegacy>().gameObject;
        boss.GetComponent<BossLegacy>().enabled = false;

    }

    public void Update()
    {
        /*//trigger all IReset object to reset.
        if (!_player.IsAlive)
        {
            //Reset objects
            /*var resetObject = FindObjectsByType(typeof(IReset), FindObjectsSortMode.None);
            foreach (var reseter in resetObject)
            {
                var gameObject = reseter.GameObject();
                if(gameObject.TryGetComponent(out IReset reset))
                    reset.Reset();
            }    #1#
            var boss = FindObjectOfType<Boss>(); boss.Reset();
            var bossParts = FindObjectsByType<BossPart>(FindObjectsSortMode.None);
            foreach (var part in bossParts)
            {
                part.Reset();
            }
            var player = FindObjectOfType<PlayerStats>(); player.Reset();
            
            //Player transition
            var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
            transition.SetTrigger("Start");
        
            StartCoroutine(EndTransition());
        }*/
        
        
        //Lock cursor
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (!lockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        //Reset key
        if (Input.GetKeyDown(KeyCode.F5))
        {
            ResetPlay();
        }
        
        //Get hud manager (time recorded)
        if (!_hudManager) return;
        // time = _hudManager.time;
    }

    public void ResetPlay()
    {
        //Add death count
        GameManager.Instance.deathCount++;
        
        var resetObj = FindObjectsByType<Reset>(FindObjectsSortMode.None);
        foreach (var obj in resetObj)
        {
            obj.ResetStats();
        }

        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        transition.SetTrigger("End");

        var navMesh = FindObjectOfType<NavMeshSurface>().gameObject;
        navMesh.SetActive(false);

        var door = GameObject.FindWithTag("InvisibleWall");
        door.SetActive(false);

        var starterTrigger = GameObject.FindWithTag("DoorTrigger");
        starterTrigger.GetComponent<BoxCollider>().enabled = true;
        
        OnGamePlayReset?.Invoke();
    }

    public void RespawnPlayer()
    {
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        transition.SetTrigger("End");

        var navMesh = FindObjectOfType<NavMeshSurface>().gameObject;
        navMesh.SetActive(false);

        var door = GameObject.FindWithTag("InvisibleWall");
        door.SetActive(false);

        var starterTrigger = GameObject.FindWithTag("DoorTrigger");
        starterTrigger.GetComponent<BoxCollider>().enabled = true;
    }

    public void ResetGameplay()
    {
        time = 0;
        deathCount = 0;
    }

    IEnumerator EndTransition()
    {
        yield return new WaitForSeconds(2f);
        var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
        transition.SetTrigger("End");
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
    }
}
