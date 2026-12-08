using UnityEngine;
using UnityEngine.Events;

// Base class for all tasks. Each task is a component placed on a GameObject in the scene:
// it extends this class and implements Begin().
public abstract class Task : MonoBehaviour
{
    public UnityEvent OnComplete { get; } = new UnityEvent();

    public abstract void Begin();

    public void Complete()
    {
        OnComplete.Invoke();
    }
}