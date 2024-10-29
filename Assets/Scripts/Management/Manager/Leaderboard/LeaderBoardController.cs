using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.UIElements;
using UnityEngine;

public class LeaderBoardController : MonoBehaviour
{
    public List<BoardFormat> boardMember;
    public SaveBoardObject dataBase;
    
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            if (i < dataBase.listData.Count)
            {
                boardMember[i].name = dataBase.listData[i].name;
                boardMember[i].time = dataBase.listData[i].time;
                boardMember[i].deathCount = dataBase.listData[i].death;
                boardMember[i].Init();
            }
            else
            {
                SetBlankText(boardMember[i]);
            }
        }
    }

    private void SetBlankText(BoardFormat item)
    {
        item.nameLabel.SetText("");
        item.timeLabel.SetText("");
        item.deathLabel.SetText("");
    }
}
[Serializable]
public class BoardFormat
{
    public TextMeshProUGUI nameLabel;
    public string name;
    public TextMeshProUGUI timeLabel;
    public float time;
    public TextMeshProUGUI deathLabel;
    public int deathCount;

    public void Init()
    {
        nameLabel.SetText(name);
        timeLabel.SetText(ConvertTimeFormat(time));
        deathLabel.SetText(deathCount.ToString());
    }

    private string ConvertTimeFormat(float time)
    {
        string newFormat = $"{(int)(time / 3600)} : {(int)((time % 3600) / 60)} : {(int)((time % 3600) % 60)}";
        return newFormat;
    }
}
