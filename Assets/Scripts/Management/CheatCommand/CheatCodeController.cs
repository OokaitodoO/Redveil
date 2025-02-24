using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class CheatCodeController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private LevelsModel level;
    
    [Header("Game objects ref")]
    [SerializeField] private GameObject consolePanel;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI logText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Ref cheat")] 
    [SerializeField] private GameObject spawner;
    [SerializeField] private GameObject startPoint;

    [Header("Events")] 
    [SerializeField] private UnityEvent OnOpenPanel;

    private Dictionary<string, CheatCommand> _cheatCommands = new Dictionary<string, CheatCommand>();

    private void Start()
    {
        consolePanel.SetActive(false);
        inputField.onEndEdit.AddListener(ProcessCheatCode);
        
        logText.SetText("");
        
        //Register cheat code
        RegisterCheat(new Cheat_Floor(this, level, spawner, startPoint));
        RegisterCheat(new Cheat_Player(this));
    }


    private void Update()
    {
        // Debug.Log($"Now selecting: {EventSystem.current.currentSelectedGameObject.name}");
        if (Input.GetKeyDown(KeyCode.BackQuote)) //Press ~
        {
            OnOpenPanel?.Invoke();
            consolePanel.SetActive(!consolePanel.activeSelf);
            if (consolePanel.activeSelf)
            {
                inputField.Select();
                Debug.Log($"Select inputfield");
            }
        }
    }

    private void ProcessCheatCode(string input)
    {
        string[] parts = input.ToLower().Trim().Split('_');

        if (parts.Length == 2 && _cheatCommands.ContainsKey(parts[0]))
        {
            _cheatCommands[parts[0]].Execute(parts[1]);
            // AddLog($"[/] Cheat Applied: {input}");
        }
        else if (parts.Length == 3 && _cheatCommands.ContainsKey(parts[0]))
        {
            _cheatCommands[parts[0]].Execute(parts[1], parts[2]);    
            // AddLog($"[/] Cheat Applied: {input}");
        }
        else
        {
            AddLog($"[X] Invalid cheat: {input}");
        }

        inputField.text = "";
        inputField.Select();
    }

    private void RegisterCheat(CheatCommand cheat)
    {
        _cheatCommands[cheat.CommandName] = cheat;
    }

    public void AddLog(string log)
    {
        logText.text += log + "\n";
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}