using UnityEngine;

public abstract class CheatCommand : ScriptableObject
{
    public abstract string CommandName { get; }
    public abstract void Execute(string param);
}
