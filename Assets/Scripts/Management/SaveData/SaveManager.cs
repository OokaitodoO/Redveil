using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
   public static SaveManager Instance;
   public SaveBoardObject dataObject;
   public string filePath;

   private void Awake()
   {
      Instance = this;
      
      filePath = Path.Combine(Application.persistentDataPath, "LeaderBoard.json");
      LoadLeaderBoardData();
   }

   private void OnApplicationQuit()
   {
      SaveLeaderBoardData();
   }

   public void AddMemberLeaderboard(GameManager.LBDataBase data)
   {
      dataObject.listData.Add(data);
      dataObject.listData.Sort((a, b) => a.time.CompareTo(b.time));
   }
   
   public void SaveLeaderBoardData()
   {
      string json = JsonUtility.ToJson(dataObject);
      File.WriteAllText(filePath, json);
      Debug.Log($"Leaderboard saved");
   }

   public void LoadLeaderBoardData()
   {
      if (File.Exists(filePath))
      {
         string json = File.ReadAllText(filePath);
         JsonUtility.FromJsonOverwrite(json, dataObject);
         dataObject.listData.Sort((a, b) => a.time.CompareTo(b.time));
         Debug.Log($"Leaderboard loaded.");
      }
      else
      {
         Debug.Log("Not found, game save.");
      }
   }
}
