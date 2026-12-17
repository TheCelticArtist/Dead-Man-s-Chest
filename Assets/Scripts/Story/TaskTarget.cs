using UnityEngine;
using UnityEngine.Events;

// An object used by an InteractTask (food, wine, diary, cannon, rope...). It needs a Collider.
// It reacts only while its task is running, and only once per task.
// The same object can be used again by a later task (e.g. the diary).
public class TaskTarget : MonoBehaviour, Interactable, TaskRelevant
{
    [Tooltip("Line the captain says when he uses it")]
    [TextArea] [SerializeField] private string line;
    [SerializeField] private AudioClip voice;

    [Tooltip("Sound played when it's used (e.g. vomit, cannon shot)")]
    [SerializeField] private AudioClip sound;
    [Tooltip("AudioSource that plays the Sound (e.g. Character/SFX, or one on this object for a 3D sound)")]
    [SerializeField] private AudioSource soundSource;

    [Tooltip("Hide this object after using it (e.g. the food is eaten)")]
    [SerializeField] private bool hideWhenUsed;

    [Tooltip("Called when it's used (e.g. show the smoke of the cannon)")]
    public UnityEvent OnUsed = new UnityEvent();

    // The task that is waiting for this object (null = nothing happens)
    private InteractTask task;

    // Needed while a task is waiting for it
    public bool IsNeededNow => task != null;

    // Called by the InteractTask when it starts
    public void Activate(InteractTask owner)
    {
        task = owner;
    }

    public void interact()
    {
        if (task == null)
            return;

        // Used: it won't react again until a task activates it
        InteractTask owner = task;
        task = null;

        Subtitles.Say(line, voice);

        if (sound != null && soundSource != null)
            soundSource.PlayOneShot(sound);

        OnUsed.Invoke();

        if (hideWhenUsed)
            gameObject.SetActive(false);

        owner.TargetUsed();
    }
}
