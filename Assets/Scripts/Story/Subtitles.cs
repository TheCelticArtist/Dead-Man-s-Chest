using System.Collections;
using TMPro;
using UnityEngine;

// The captain's lines at the bottom of the screen. Put it on a TextMeshPro text of the game Canvas,
// together with an AudioSource for the voice clips (Output: the Effects group of the MainMixer).
// Any script can call Subtitles.Say("line", voiceClip, volume): it returns how many seconds the line lasts.
// Optional Background: an Image placed BEFORE the text in the Hierarchy (so it's drawn behind it):
// the script fits it around the words and hides it when there is no line.
[RequireComponent(typeof(TextMeshProUGUI))]
[RequireComponent(typeof(AudioSource))]
public class Subtitles : MonoBehaviour
{
    [Tooltip("Seconds a line stays on screen at least")]
    [SerializeField] private float minDuration = 2.5f;
    [Tooltip("Extra time for each letter, so long lines stay on screen longer")]
    [SerializeField] private float secondsPerLetter = 0.06f;

    [Header("Background")]
    [Tooltip("Image behind the line, resized around the words (not a parent of this text!)")]
    [SerializeField] private RectTransform background;
    [Tooltip("Space between the words and the edge of the background, in pixels (left/right, top/bottom)")]
    [SerializeField] private Vector2 padding = new Vector2(28f, 12f);

    private static Subtitles instance;

    private TMP_Text text;
    private AudioSource voice;
    private float baseVolume;
    private Coroutine hideRoutine;

    // True while a line is on screen
    public static bool IsShowing
    {
        get { return instance != null && instance.text.text != ""; }
    }

    void Awake()
    {
        instance = this;
        text = GetComponent<TMP_Text>();
        voice = GetComponent<AudioSource>();
        baseVolume = voice.volume;
        text.text = "";

        if (background != null)
        {
            // Placed and sized by this script: centered on the words
            background.anchorMin = new Vector2(0.5f, 0.5f);
            background.anchorMax = new Vector2(0.5f, 0.5f);
            background.pivot = new Vector2(0.5f, 0.5f);
            background.gameObject.SetActive(false);
        }
    }

    // Shows the line (and plays the voice clip, if there is one). Returns its duration in seconds.
    // volume: 1 = the Volume of this AudioSource, 0.5 = half of it
    public static float Say(string line, AudioClip clip = null, float volume = 1f)
    {
        if (line == null)
            line = "";

        // Nothing to say
        if (instance == null || (line == "" && clip == null))
            return 0f;

        return instance.Show(line, clip, volume);
    }

    // Plays a voice clip without a subtitle (e.g. the captain reading a letter)
    public static void PlayVoice(AudioClip clip, float volume = 1f)
    {
        if (instance == null || clip == null)
            return;

        instance.voice.Stop();
        instance.voice.clip = clip;
        instance.voice.volume = instance.baseVolume * volume;
        instance.voice.Play();
    }

    // Stops the voice clip that is playing
    public static void StopVoice()
    {
        if (instance != null)
            instance.voice.Stop();
    }

    private float Show(string line, AudioClip clip, float volume)
    {
        float duration = Mathf.Max(minDuration, line.Length * secondsPerLetter);

        if (clip != null)
        {
            voice.Stop();
            voice.clip = clip;
            voice.volume = baseVolume * volume;
            voice.Play();

            // The line stays at least until the voice clip is over
            duration = Mathf.Max(duration, clip.length);
        }

        text.text = line;
        FitBackground();

        // A new line replaces the old one: restart the timer
        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideAfter(duration));
        return duration;
    }

    private IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        text.text = "";
        FitBackground();
    }

    // Puts the background around the words (or hides it when there are none)
    private void FitBackground()
    {
        if (background == null)
            return;

        bool hasWords = text.text != "";
        background.gameObject.SetActive(hasWords);

        if (!hasWords)
            return;

        // Builds the text now, so its size is known in this frame
        text.ForceMeshUpdate();
        Bounds bounds = text.textBounds;

        background.position = text.rectTransform.TransformPoint(bounds.center);
        background.sizeDelta = new Vector2(bounds.size.x + padding.x * 2f, bounds.size.y + padding.y * 2f);
    }
}
