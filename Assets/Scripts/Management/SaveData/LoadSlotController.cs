using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadSlotController : MonoBehaviour
{
    public List<LoadSlot> listLoadSlot;

    private void Awake()
    {
        if (listLoadSlot.Count != 0)
        {
            for (int i = 0; i < 4; i++)
            {
                listLoadSlot[i].isExist = PlayerPrefs.HasKey("SavedSlot"+(i+1));   
            }
        }
        
    }
}
