using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// A page of text over the screen: the diary letters and the Navy report.
// Put it on the game Canvas (always active) and drag in the page panel and its texts.
// The Page step of a Cutscene opens it and waits until the player presses the interact key.
// It can also play a voice reading the page: it stops when the page is closed.
public class LetterPage : MonoBehaviour
{
    [Tooltip("The panel shown with the page (it's hidden at the start)")]
    [SerializeField] private GameObject page;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text hintText;

    [Header("Close key")]
    [SerializeField] private InputActionReference interactAction;
    [Tooltip("Control scheme whose key is shown (e.g. Keyboard&Mouse or Gamepad)")]
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";
    [SerializeField] private string hint = "Press {key} to continue";
    [Tooltip("Seconds before the page can be closed, so it isn't skipped by mistake")]
    [SerializeField] private float minTime = 1.5f;

    private static LetterPage instance;

    // True while a page is on screen (the PlayerInteractor ignores the key meanwhile)
    public static bool IsOpen
    {
        get { return instance != null && instance.page.activeSelf; }
    }

    void Awake()
    {
        instance = this;
        page.SetActive(false);
    }

    // Shows the page (with an optional voice reading it) and waits until the player closes it
    public static IEnumerator Show(string text, AudioClip voice = null, float volume = 1f)
    {
        if (instance == null)
            yield break;

        yield return instance.ShowRoutine(text, voice, volume);
    }

    private IEnumerator ShowRoutine(string text, AudioClip voice, float volume)
    {
        bodyText.text = text;
        hintText.text = "";
        page.SetActive(true);

        // The voice plays from the Subtitles AudioSource (Voices group of the mixer)
        Subtitles.PlayVoice(voice, volume);

        yield return new WaitForSeconds(minTime);

        hintText.text = hint.Replace("{key}", KeyName.Of(interactAction, bindingGroup));

        // Wait for the interact key (ignored while the game is paused)
        while (PauseMenu.IsPaused || !interactAction.action.WasPressedThisFrame())
            yield return null;

        // Page closed: the voice stops too, even if it wasn't over
        if (voice != null)
            Subtitles.StopVoice();

        page.SetActive(false);
    }
}
