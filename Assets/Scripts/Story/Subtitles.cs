using System.Collections;
using TMPro;
using UnityEngine;

// The captain's lines at the bottom of the screen. Put it on a TextMeshPro text of the game Canvas,
// together with an AudioSource for the voice clips (Output: the Effects group of the MainMixer).
// Any script can call Subtitles.Say("line", voiceClip): it returns how many seconds the line lasts.
[RequireComponent(typeof(TextMeshProUGUI))]
[RequireComponent(typeof(AudioSource))]
public class Subtitles : MonoBehaviour
{
    [Tooltip("Seconds a line stays on screen at least")]
    [SerializeField] private float minDuration = 2.5f;
    [Tooltip("Extra time for each letter, so long lines stay on screen longer")]
    [SerializeField] private float secondsPerLetter = 0.06f;

    private static Subtitles instance;

    private TMP_Text text;
    private AudioSource voice;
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
        text.text = "";
    }

    // Shows the line (and plays the voice clip, if there is one). Returns its duration in seconds.
    public static float Say(string line, AudioClip clip = null)
    {
        if (line == null)
            line = "";

        // Nothing to say
        if (instance == null || (line == "" && clip == null))
            return 0f;

        return instance.Show(line, clip);
    }

    private float Show(string line, AudioClip clip)
    {
        float duration = Mathf.Max(minDuration, line.Length * secondsPerLetter);

        if (clip != null)
        {
            voice.Stop();
            voice.clip = clip;
            voice.Play();

            // The line stays at least until the voice clip is over
            duration = Mathf.Max(duration, clip.length);
        }

        text.text = line;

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
    }
}
