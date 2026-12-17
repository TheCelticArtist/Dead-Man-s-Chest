using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// End credits, after the last task. Put it on the EndCreditsPanel: last child of the Canvas (drawn over
// everything), inactive in the scene, with a Canvas Group and an Audio Source for the music.
// The GameManager calls Play() instead of loading the End Scene at once.
[RequireComponent(typeof(CanvasGroup))]
public class EndCredits : MonoBehaviour
{
    [Tooltip("The scrolling credits inside this panel (Loop off)")]
    [SerializeField] private CreditsRoll roll;

    [Header("Music")]
    [Tooltip("Plays the credits music: put the clip on it, Play On Awake off, Loop off, Output = the Music group")]
    [SerializeField] private AudioSource music;

    [Tooltip("Seconds to fade out the sounds of the game (sea, music, whispers...) when the credits start")]
    [SerializeField] private float gameSoundsFadeTime = 2f;

    [Tooltip("Seconds to fade out the credits music at the end, before the main menu")]
    [SerializeField] private float musicFadeTime = 2.5f;

    [Header("Panel")]
    [Tooltip("Seconds for the panel to appear")]
    [SerializeField] private float fadeInTime = 1.5f;

    [Header("Skip (optional)")]
    [Tooltip("Key that skips the credits (empty = they can't be skipped)")]
    [SerializeField] private InputActionReference skipAction;

    [Tooltip("The skip key works only after these seconds: the same key closes the last page")]
    [SerializeField] private float skipAfter = 3f;

    [Tooltip("Text shown when the credits can be skipped. {key} = the skip key")]
    [SerializeField] private TMP_Text skipHint;

    [Tooltip("Control scheme used to write the key name")]
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";

    private CanvasGroup group;
    private string hintTemplate;

    public void Play(Action onDone)
    {
        gameObject.SetActive(true);
        StartCoroutine(Run(onDone));
    }

    private IEnumerator Run(Action onDone)
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;

        // The player stays still while the credits roll
        FirstPersonController.Locked = true;

        if (skipHint != null)
        {
            hintTemplate = skipHint.text;
            skipHint.gameObject.SetActive(false);
        }

        // Every other sound of the scene fades out, then the credits music starts
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (source != music && source.isPlaying)
                StartCoroutine(FadeOut(source, gameSoundsFadeTime));
        }

        if (music != null)
            music.Play();
        else
            Debug.LogWarning("EndCredits: Music is empty, the credits roll in silence", this);

        for (float t = 0f; t < fadeInTime; t += Time.deltaTime)
        {
            group.alpha = t / fadeInTime;
            yield return null;
        }
        group.alpha = 1f;

        // Wait for the text to leave the screen, or for the skip key
        float elapsed = fadeInTime;
        while (roll != null && !roll.IsFinished)
        {
            elapsed += Time.deltaTime;
            bool canSkip = skipAction != null && elapsed >= skipAfter;

            if (canSkip && skipHint != null && !skipHint.gameObject.activeSelf)
            {
                skipHint.text = hintTemplate.Replace("{key}", KeyName.Of(skipAction, bindingGroup));
                skipHint.gameObject.SetActive(true);
            }

            if (canSkip && !PauseMenu.IsPaused && skipAction.action.WasPressedThisFrame())
                break;

            yield return null;
        }

        if (skipHint != null)
            skipHint.gameObject.SetActive(false);

        if (music != null && music.isPlaying)
            yield return FadeOut(music, musicFadeTime);
        else
            yield return new WaitForSeconds(musicFadeTime);

        onDone?.Invoke();
    }

    private static IEnumerator FadeOut(AudioSource source, float seconds)
    {
        float startVolume = source.volume;

        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, 0f, t / seconds);
            yield return null;
        }

        source.Stop();
        source.volume = startVolume;
    }
}
