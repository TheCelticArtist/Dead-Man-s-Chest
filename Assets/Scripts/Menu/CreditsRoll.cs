using System;
using UnityEngine;

// Credits that scroll up inside an area. Put this on the area: a RectTransform with a Rect Mask 2D.
// The text starts just under the bottom edge of the area and goes up until it has left from the top.
// Text setup: anchors bottom-center, pivot (0.5, 1), Pos Y 0, Content Size Fitter with Vertical Fit = Preferred Size.
// Used by the Credits panel of the main menu (Loop on) and by the end credits (Loop off).
[RequireComponent(typeof(RectTransform))]
public class CreditsRoll : MonoBehaviour
{
    [Tooltip("The credits text, child of this area")]
    [SerializeField] private RectTransform text;

    [Tooltip("Pixels per second")]
    [SerializeField] private float speed = 60f;

    [Tooltip("On: when the text has gone, it starts again from the bottom (main menu). Off: it stops and the credits are finished (end credits)")]
    [SerializeField] private bool loop = true;

    [Tooltip("Seconds with the area empty before starting again or finishing")]
    [SerializeField] private float pauseAtEnd = 1f;

    // Called once when the text has left the area (only with Loop off)
    public event Action Finished;

    public bool IsFinished { get; private set; }

    private RectTransform area;
    private Vector2 startPosition;
    private float emptyTime;

    void Awake()
    {
        area = (RectTransform)transform;

        if (text != null)
            startPosition = text.anchoredPosition;
        else
            Debug.LogWarning("CreditsRoll: Text is empty, nothing will scroll", this);
    }

    // Every time the panel opens, the credits start again from the bottom
    void OnEnable()
    {
        Restart();
    }

    public void Restart()
    {
        IsFinished = false;
        emptyTime = 0f;

        if (text != null)
            text.anchoredPosition = startPosition;
    }

    void Update()
    {
        if (text == null || IsFinished)
            return;

        // The pivot is at the top of the text: the text has gone when its bottom edge is past the top of the area
        float gonePosition = startPosition.y + area.rect.height + text.rect.height;

        if (text.anchoredPosition.y < gonePosition)
        {
            text.anchoredPosition += Vector2.up * speed * Time.deltaTime;
            return;
        }

        emptyTime += Time.deltaTime;
        if (emptyTime < pauseAtEnd)
            return;

        if (loop)
        {
            Restart();
            return;
        }

        IsFinished = true;
        Finished?.Invoke();
    }
}
