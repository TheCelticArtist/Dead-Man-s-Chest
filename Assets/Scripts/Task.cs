using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Base class for all tasks. Each task is a component on a GameObject in the scene:
// it extends this class and implements Begin(). The GameManager starts them one after another.
public abstract class Task : MonoBehaviour
{
    [Header("Story")]
    [Tooltip("Time of day when this task starts (0-24: 14.5 = 14:30, 1 = 1:00 at night). -1 = keep the current time")]
    public float hour = -1f;

    [Tooltip("Line the captain says when the task starts")]
    [TextArea] public string startLine;
    public AudioClip startVoice;
    [Range(0f, 1f)] public float startVolume = 1f;

    [Tooltip("Line the captain says when the task is complete")]
    [TextArea] public string endLine;
    public AudioClip endVoice;
    [Range(0f, 1f)] public float endVolume = 1f;

    [Tooltip("Where the player appears when a save starts from this task (empty = where he is in the scene)")]
    public Transform loadPoint;

    [Header("Events")]
    [Tooltip("Called when the task starts (e.g. play the wind sound)")]
    public UnityEvent OnBegin = new UnityEvent();
    [Tooltip("Called when the task is complete. The GameManager uses it to start the next task")]
    public UnityEvent OnComplete = new UnityEvent();

    // Called by the GameManager
    public void StartTask()
    {
        DayCycle.GoTo(hour);
        Subtitles.Say(startLine, startVoice, startVolume);
        OnBegin.Invoke();
        Begin();
    }

    // Each task does its own thing here
    public abstract void Begin();

    // Call this when the task is done
    public void Complete()
    {
        StartCoroutine(Finish());
    }

    private IEnumerator Finish()
    {
        // Say the end line, then wait until no line is on screen,
        // so the next task's line doesn't cover it
        Subtitles.Say(endLine, endVoice, endVolume);

        while (Subtitles.IsShowing)
            yield return null;

        OnComplete.Invoke();
    }
}
