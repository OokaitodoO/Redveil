using UnityEngine;

[CreateAssetMenu(fileName = "MonsterSettingPreset",
    menuName = "MyScripts/MonsterSettingPreset",
    order = 1)]
public class MonsterSettingPreset : ScriptableObject
{
    [Header("Setting")] 
    public float maxHealth;
    public LayerMask playerLayer;
}
