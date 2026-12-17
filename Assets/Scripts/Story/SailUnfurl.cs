using System.Collections;
using UnityEngine;

// A sail that goes from open to closed (and back, if needed).
// Close(): the cloth of the open sail rolls up towards the yard, then the closed model takes its place.
// Open(): the closed model disappears and the cloth unrolls down from the yard.
// Call Close() from the On Used () of a TaskTarget on this object (e.g. in 09_Sails).
public class SailUnfurl : MonoBehaviour
{
    [Tooltip("The whole closed sail model")]
    [SerializeField] private GameObject closedSail;

    [Tooltip("The open sail model without its cloth (mast, yard, flag, ropes...)")]
    [SerializeField] private GameObject openSail;

    [Tooltip("An empty at the TOP of the cloth (on the yard), Rotation 0,0,0, with the cloth meshes inside it: the cloth rolls up to here")]
    [SerializeField] private Transform cloth;

    [Header("Start")]
    [Tooltip("On: the sail is open when the game starts and a task closes it. Off: it starts closed")]
    [SerializeField] private bool startOpen = true;

    [Tooltip("The task that closes the sail (e.g. 09_Sails). If a save starts after it, the sail is already closed")]
    [SerializeField] private Task closedBy;

    [Header("Animation")]
    [Tooltip("Seconds to roll up or unroll")]
    [SerializeField] private float duration = 1.2f;

    [Tooltip("How much of the cloth is still hanging when the closed model takes its place: where the folded sail of the closed model ends (0.3 = a third)")]
    [SerializeField, Range(0f, 1f)] private float closedLength = 0.3f;

    [Tooltip("Opening only: how much the cloth goes past its length and snaps back, like a sail catching the wind (0 = none)")]
    [SerializeField, Range(0f, 2f)] private float snap = 1f;

    public bool IsOpen { get; private set; }

    private Vector3 fullScale;
    private bool moving;

    void Awake()
    {
        fullScale = cloth.localScale;
        Show(startOpen);
    }

    // Start (after every Awake): the GameManager knows which task the game starts from
    void Start()
    {
        if (IsOpen && closedBy != null && GameManager.StartedAfter(closedBy))
            Show(false);
    }

    public void Close()
    {
        if (!IsOpen || moving)
            return;

        StartCoroutine(RollUp());
    }

    public void Open()
    {
        if (IsOpen || moving)
            return;

        StartCoroutine(Unroll());
    }

    // Open or closed at once, without animation
    private void Show(bool open)
    {
        IsOpen = open;
        closedSail.SetActive(!open);
        openSail.SetActive(open);
        cloth.gameObject.SetActive(open);
        cloth.localScale = fullScale;
    }

    private IEnumerator RollUp()
    {
        moving = true;
        IsOpen = false;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float k = time / duration;

            // Starts slowly, speeds up, slows down again at the yard
            float ease = k * k * (3f - 2f * k);
            SetLength(Mathf.Lerp(1f, closedLength, ease));
            yield return null;
        }

        // The folded sail of the closed model takes the place of the rolled-up cloth
        Show(false);
        moving = false;
    }

    private IEnumerator Unroll()
    {
        moving = true;
        IsOpen = true;

        closedSail.SetActive(false);
        openSail.SetActive(true);
        cloth.gameObject.SetActive(true);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float k = time / duration;

            // Goes down fast, slightly past its length, then settles (an "ease out back" curve)
            float s = k - 1f;
            float curve = 1f + (snap + 1f) * s * s * s + snap * s * s;
            SetLength(Mathf.LerpUnclamped(closedLength, 1f, curve));
            yield return null;
        }

        SetLength(1f);
        moving = false;
    }

    private void SetLength(float length)
    {
        cloth.localScale = new Vector3(fullScale.x, fullScale.y * Mathf.Max(length, 0.02f), fullScale.z);
    }
}
