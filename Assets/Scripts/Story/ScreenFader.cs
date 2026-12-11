using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// A colored Image over the whole screen, used for fades and flashes by the cutscenes.
// Put it on an Image that covers the whole game Canvas, with Color alpha 0.
[RequireComponent(typeof(Image))]
public class ScreenFader : MonoBehaviour
{
    private static ScreenFader instance;

    private Image image;

    void Awake()
    {
        instance = this;
        image = GetComponent<Image>();

        // The Image must never block the mouse
        image.raycastTarget = false;
    }

    // From the current color to "color" with the given alpha (1 = full screen, 0 = clear),
    // in "seconds" seconds. Returns what to wait for (null if it's done at once).
    public static IEnumerator Fade(Color color, float alpha, float seconds)
    {
        if (instance == null)
            return null;

        Color to = new Color(color.r, color.g, color.b, alpha);

        if (seconds <= 0f)
        {
            instance.image.color = to;
            return null;
        }

        return instance.FadeRoutine(to, seconds);
    }

    // Clears the screen, keeping the color of the last fade (black, white, red...)
    public static IEnumerator FadeIn(float seconds)
    {
        if (instance == null)
            return null;

        return Fade(instance.image.color, 0f, seconds);
    }

    // The color covers the screen at once, then fades away
    public static IEnumerator Flash(Color color, float seconds)
    {
        if (instance == null)
            return null;

        instance.image.color = new Color(color.r, color.g, color.b, 1f);
        return Fade(color, 0f, seconds);
    }

    private IEnumerator FadeRoutine(Color to, float seconds)
    {
        Color from = image.color;

        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            image.color = Color.Lerp(from, to, time / seconds);
            yield return null;
        }

        image.color = to;
    }
}
