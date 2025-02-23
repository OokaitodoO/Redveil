using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;

public class CheatCodeController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private LevelsModel level;
    
    [Header("Game objects ref")]
    [SerializeField] private GameObject consolePanel;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI logText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Events")] 
    [SerializeField] private UnityEvent OnOpenPanel;

    private Dictionary<string, CheatCommand> _cheatCommands = new Dictionary<string, CheatCommand>();

    private void Start()
    {
        consolePanel.SetActive(false);
        inputField.onEndEdit.AddListener(ProcessCheatCode);
        
        logText.SetText("");
        
        //Register cheat code
        RegisterCheat(new Cheat_Floor(level));
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.BackQuote)) //Press ~
        {
            OnOpenPanel?.Invoke();
            consolePanel.SetActive(!consolePanel.activeSelf);
            if (consolePanel.activeSelf)
            {
                inputField.Select();
            }
        }
    }

    private void ProcessCheatCode(string input)
    {
        string[] parts = input.ToLower().Trim().Split('_');

        if (parts.Length == 2 && _cheatCommands.ContainsKey(parts[0]))
        {
            _cheatCommands[parts[0]].Execute(parts[1]);
            AddLog($"Cheat Applied: {input}");
        }
        else
        {
            AddLog($"Invalid cheat: {input}");
        }

        inputField.text = "";
        inputField.Select();
    }

    private void RegisterCheat(CheatCommand cheat)
    {
        _cheatCommands[cheat.CommandName] = cheat;
    }

    private void AddLog(string log)
    {
        logText.text += log + "\n";
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}