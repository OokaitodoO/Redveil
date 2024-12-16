using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Scriptable Objects/Skill")]
public class SkillModel : ScriptableObject
{
    [SerializeField] private bool isFirst;
    [SerializeField] private bool isUnlock;
    private void OnValidate()
    {
        isUnlock = isFirst ? true : false;
    }

    public bool GetIsUnlock()
    {
        return isUnlock;
    }

    public void UnLock()
    {
        isUnlock = true;
    }
}
