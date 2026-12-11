using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What a cutscene step does
public enum StepType
{
    LockPlayer,     // the player can't move or look around
    UnlockPlayer,   // the player can move again
    FadeOut,        // the screen goes to a color (black by default)
    FadeIn,         // the screen comes back
    Flash,          // the screen flashes a color, then clears
    Line,           // a subtitle, with an optional voice clip
    Wait,           // waits some seconds
    Sound,          // plays a sound
    Page,           // shows a page (diary, report) until the player presses the interact key
    Show,           // activates a GameObject
    Hide,           // deactivates a GameObject
    MoveCamera,     // moves the camera to a point
    ReturnCamera,   // brings the camera back to the player's head
    Volume          // changes the Weight of a post-processing Volume (glare, red vision...)
}

// One step of a cutscene. Each type uses only some of the fields: the Inspector shows only those.
[Serializable]
public class CutsceneStep
{
    public StepType type;
    [TextArea(2, 8)] public string text;
    public AudioClip sound;
    [Range(0f, 1f)] public float volume = 1f;
    public float duration;
    public GameObject target;
    public Color color = Color.black;
    public float value = 1f;
}

// A cutscene: a list of steps played one after another.
// It's a Task, so it goes in the GameManager list like the others.
public class Cutscene : Task
{
    [Tooltip("Plays the Sound steps that have no Target (Output: the Effects group of the MainMixer)")]
    [SerializeField] private AudioSource soundSource;

    [SerializeField] private List<CutsceneStep> steps = new List<CutsceneStep>();

    // Where the camera was before a Move Camera step, so Return Camera can bring it back
    private static bool cameraMoved;
    private static Vector3 cameraHomePosition;
    private static Quaternion cameraHomeRotation;

    void Awake()
    {
        // New scene: the camera is in its place
        cameraMoved = false;
    }

    public override void Begin()
    {
        Objective.Hide();
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        foreach (CutsceneStep step in steps)
        {
            // Instant steps (lock, show, hide...) happen right away, in the same frame:
            // we wait only for the steps that take time
            object wait = RunStep(step);

            if (wait != null)
                yield return wait;
        }

        // At the end the player is always free again, with the camera on his head
        ReturnCamera(0f);
        FirstPersonController.Locked = false;

        Complete();
    }

    // Does the step. Returns what to wait for, or null if the step is already done.
    private object RunStep(CutsceneStep step)
    {
        switch (step.type)
        {
            case StepType.LockPlayer:
                FirstPersonController.Locked = true;
                return null;

            case StepType.UnlockPlayer:
                FirstPersonController.Locked = false;
                return null;

            case StepType.FadeOut:
                return ScreenFader.Fade(step.color, 1f, step.duration);

            case StepType.FadeIn:
                return ScreenFader.FadeIn(step.duration);

            case StepType.Flash:
                return ScreenFader.Flash(step.color, step.duration);

            case StepType.Line:
                // Duration 0 = as long as the subtitle lasts
                float lineTime = Subtitles.Say(step.text, step.sound, step.volume);
                return new WaitForSeconds(step.duration > 0f ? step.duration : lineTime);

            case StepType.Wait:
                return new WaitForSeconds(step.duration);

            case StepType.Sound:
                PlaySound(step);
                return null;

            case StepType.Page:
                return LetterPage.Show(step.text, step.sound, step.volume);

            case StepType.Show:
                step.target.SetActive(true);
                return null;

            case StepType.Hide:
                step.target.SetActive(false);
                return null;

            case StepType.MoveCamera:
                return MoveCamera(step.target.transform, step.duration);

            case StepType.ReturnCamera:
                return ReturnCamera(step.duration);

            case StepType.Volume:
                Volume volume = step.target.GetComponent<Volume>();
                float startWeight = volume.weight;
                return Animate(step.duration, t => volume.weight = Mathf.Lerp(startWeight, step.value, t));
        }

        return null;
    }

    private void PlaySound(CutsceneStep step)
    {
        // No Target: the sound plays from the cutscene's Sound Source (no clip yet = nothing).
        // Volume 1 = the Volume of the Sound Source, 0.5 = half of it.
        if (step.target == null)
        {
            if (step.sound != null)
                soundSource.PlayOneShot(step.sound, step.volume);

            return;
        }

        // With a Target (an AudioSource in the scene, e.g. whispers in the hold):
        // it's activated and plays the step's sound, or its own clip if the step has none.
        // The step's Volume becomes the Volume of that AudioSource.
        step.target.SetActive(true);
        AudioSource source = step.target.GetComponent<AudioSource>();

        if (step.sound != null)
            source.clip = step.sound;

        source.volume = step.volume;
        source.Play();
    }

    private IEnumerator MoveCamera(Transform point, float seconds)
    {
        Transform cam = Camera.main.transform;

        // Remember where the camera is on the player's head (only the first time)
        if (!cameraMoved)
        {
            cameraHomePosition = cam.localPosition;
            cameraHomeRotation = cam.localRotation;
            cameraMoved = true;
        }

        Vector3 startPosition = cam.position;
        Quaternion startRotation = cam.rotation;

        return Animate(seconds, t => cam.SetPositionAndRotation(
            Vector3.Lerp(startPosition, point.position, t),
            Quaternion.Slerp(startRotation, point.rotation, t)));
    }

    private IEnumerator ReturnCamera(float seconds)
    {
        if (!cameraMoved)
            return null;

        cameraMoved = false;

        Transform cam = Camera.main.transform;
        Vector3 startPosition = cam.localPosition;
        Quaternion startRotation = cam.localRotation;

        return Animate(seconds, t =>
        {
            cam.localPosition = Vector3.Lerp(startPosition, cameraHomePosition, t);
            cam.localRotation = Quaternion.Slerp(startRotation, cameraHomeRotation, t);
        });
    }

    // Calls apply(t) with t going smoothly from 0 to 1 in "seconds" seconds.
    // Returns what to wait for (null if seconds is 0: then it's done at once).
    private static IEnumerator Animate(float seconds, Action<float> apply)
    {
        if (seconds <= 0f)
        {
            apply(1f);
            return null;
        }

        return AnimateRoutine(seconds, apply);
    }

    private static IEnumerator AnimateRoutine(float seconds, Action<float> apply)
    {
        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            apply(Mathf.SmoothStep(0f, 1f, time / seconds));
            yield return null;
        }

        apply(1f);
    }
}
