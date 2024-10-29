using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotController : MonoBehaviour
{
    public List<SaveSlot> listSaveSlot;
    private void Awake()
    {
        if (listSaveSlot.Count != 0)
        {
            for (int i=0; i<4; i++)
            {
                listSaveSlot[i].isExist = PlayerPrefs.HasKey("SavedSlot"+(i+1));
            }    
        }
        
    }

    public void GiveSlotOrder(int order)
    {
        GameManager.Instance.saveSlotOrder = order;
    }

    public void CreateSave()
    {
        PlayerPrefs.SetInt("SavedSlot"+GameManager.Instance.saveSlotOrder, 1);
        PlayerPrefs.SetString("SavedSlot"+GameManager.Instance.saveSlotOrder+"_Name", GameManager.Instance.playerName);
        PlayerPrefs.Save();
    }

    private void Update()
    {
        // if (Input.GetKeyDown(KeyCode.F1))
        // {
        //     PlayerPrefs.SetInt("SavedSlot1", 1);
        //     PlayerPrefs.Save();
        //     Debug.Log($"Saved slot 1");
        // }
        //
        // if (Input.GetKeyDown(KeyCode.F4))
        // {
        //     PlayerPrefs.SetInt("SavedSlot"+(0+1), 1);
        //     PlayerPrefs.Save();
        //     Debug.Log($"Saved slot + 0 + 1");
        // }
        //
        // if (Input.GetKeyDown(KeyCode.F2))
        // {
        //     listSaveSlot[0].isExist = PlayerPrefs.HasKey("SavedSlot"+0+1);
        //     Debug.Log("Loaded slot1 : "+PlayerPrefs.HasKey("SavedSlot1"));
        // }
        //
        // if (Input.GetKeyDown(KeyCode.F3))
        // {
        //     PlayerPrefs.DeleteAll();
        //     Debug.Log($"Delete all key");
        // }
    }
}
