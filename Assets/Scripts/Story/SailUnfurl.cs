using System.Collections;
using UnityEngine;

// A sail that goes from closed to open with a small animation: the open sail unrolls
// from the top and swells in the wind. Call Open() from the On Used () of a TaskTarget
// (the rope, or the closed sail itself).
public class SailUnfurl : MonoBehaviour
{
    [Tooltip("The model of the closed sail: it disappears")]
    [SerializeField] private GameObject closedSail;
    [Tooltip("An empty at the TOP of the sail (on the yard), with the open sail model inside it: it unrolls from here")]
    [SerializeField] private Transform openSailPivot;
    [Tooltip("Seconds to unroll")]
    [SerializeField] private float duration = 1.2f;
    [Tooltip("How much it swells in the wind at the end (0 = no swell)")]
    [SerializeField] private float billow = 0.25f;

    private bool isOpen;

    void Awake()
    {
        // At the start the sail is closed
        if (!isOpen)
            openSailPivot.gameObject.SetActive(false);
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
        Vector3 fullScale = openSailPivot.localScale;

        closedSail.SetActive(false);
        openSailPivot.gameObject.SetActive(true);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float k = time / duration;

            // Unrolls downwards (Y grows), fast at first
            float down = 1f - (1f - k) * (1f - k);

            // Swells forward (Z) in the middle of the animation, then settles
            float swell = 1f + Mathf.Sin(k * Mathf.PI) * billow;

            openSailPivot.localScale = new Vector3(fullScale.x, fullScale.y * Mathf.Max(down, 0.02f), fullScale.z * swell);
            yield return null;
        }

        openSailPivot.localScale = fullScale;
    }
}
