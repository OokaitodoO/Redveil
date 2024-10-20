using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class SaveSlotPlayer : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public string playerName;
    public string loadFileName;
    public bool existSave;
    
    private void Start()
    {
        if (File.Exists(Application.dataPath + "/" + loadFileName + ".json"))
        {
            LoadFromJson(loadFileName);
            nameText.SetText(playerName);
            existSave = true;
        }
    }

    public void SaveToJson()
    {
        PlayerInfo playerInfo = new PlayerInfo();
        playerInfo._name = playerName;
        
        string filePath = Application.dataPath + "/" + loadFileName + ".json";
        Debug.Log($"FilePath = {filePath}");
        string json = JsonUtility.ToJson(playerInfo, true);
        File.WriteAllText(filePath, json);
        Debug.Log($"Saved!");
    }

    public void LoadFromJson(string fileName)
    {
        string filePath = Application.dataPath + "/" + fileName + ".json";
        string json = File.ReadAllText(filePath);
        PlayerInfo playerInfo = JsonUtility.FromJson<PlayerInfo>(json);

        playerName = playerInfo._name;
    }


}

[Serializable]
public class PlayerInfo
{
    public string _name;
}
