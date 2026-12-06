using UnityEngine;
using UnityEngine.Events;

// Use this class to specify tasks. Each specific task has to extend this one and implements its methods
public abstract class Task
{
    public UnityEvent OnComplete { get; } = new UnityEvent();

    public abstract void Begin();

    public void Complete()
    {
        OnComplete.Invoke();
    }
}
