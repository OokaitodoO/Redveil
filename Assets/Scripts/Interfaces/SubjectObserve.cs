using System.Collections.Generic;
using UnityEngine;

public abstract class SubjectObserve : MonoBehaviour
{
    // protected IView View;
    private readonly List<IView> _views = new List<IView>();

    public void Register(IView view)
    {
        _views.Add(view);
    }

    public void NotifyObserver()
    {
        if (_views.Count != 0)
        {
            foreach (IView view in _views)
            {
                view.Notify();
            }    
        }
    }
}
