using System.Collections;
using UnityEngine;

// A sail that goes from closed to open: the closed model disappears, the open model
// (mast, yard, flag...) appears at once, and only its cloth unrolls from the yard downwards.
// Call Open() from the On Used () of a TaskTarget (e.g. on the closed sail).
public class SailUnfurl : MonoBehaviour
{
    [Tooltip("The whole closed sail model: it disappears")]
    [SerializeField] private GameObject closedSail;
    [Tooltip("The open sail model without its cloth (mast, yard, flag...): it appears at once")]
    [SerializeField] private GameObject openSail;
    [Tooltip("An empty at the TOP of the cloth (on the yard), Rotation 0,0,0, with the cloth meshes inside it: it unrolls from here")]
    [SerializeField] private Transform cloth;
    [Tooltip("Seconds to unroll")]
    [SerializeField] private float duration = 1.2f;
    [Tooltip("How much the cloth goes past its length and snaps back, like a sail catching the wind (0 = none)")]
    [SerializeField, Range(0f, 2f)] private float snap = 1f;

    private bool isOpen;

    void Awake()
    {
        // At the start the sail is closed
        if (!isOpen)
        {
            openSail.SetActive(false);
            cloth.gameObject.SetActive(false);
        }
    }

    public void Open()
    {
        if (isOpen)
            return;

        isOpen = true;
        StartCoroutine(Unroll());
    }

    private IEnumerator Unroll()
    {
        Vector3 fullScale = cloth.localScale;

        closedSail.SetActive(false);
        openSail.SetActive(true);
        cloth.gameObject.SetActive(true);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float k = time / duration;

            // Goes down fast, slightly past its length, then settles (an "ease out back" curve)
            float s = k - 1f;
            float length = 1f + (snap + 1f) * s * s * s + snap * s * s;

            cloth.localScale = new Vector3(fullScale.x, fullScale.y * Mathf.Max(length, 0.02f), fullScale.z);
            yield return null;
        }

        cloth.localScale = fullScale;
    }
}
