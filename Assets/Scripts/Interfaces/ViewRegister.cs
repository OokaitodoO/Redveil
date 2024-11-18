using UnityEngine;

public abstract class ViewRegister : MonoBehaviour
{
    protected IView View; 
    public void Register(IView view)
    {
        View = view;
    }
}
