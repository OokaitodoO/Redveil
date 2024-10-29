using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewData",
    menuName = "MyScripts/Data")]
public class SaveBoardObject : ScriptableObject
{
    public List<GameManager.LBDataBase> listData;
}
