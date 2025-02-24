using UnityEngine;

public abstract class CheatCommand
{
    public abstract string CommandName { get; }
    public abstract void Execute(string param);
    public abstract void Execute(string param, string param2);
}
