using UnityEngine;

// A spot of dirt/leaves on the floor. It must be a child of the SweepTask GameObject.
// Look at it with the broom in hand and press interact: it shrinks at each stroke,
// then disappears. Its Box Collider keeps the starting size in the world,
// so the last, smallest stroke is as easy to hit as the first one.
public class DirtSpot : MonoBehaviour, Interactable, TaskRelevant
{
    [SerializeField] private int sweepsNeeded = 3;

    private SweepTask task;
    private int sweeps;
    private Vector3 startScale;

    private BoxCollider box;
    private Vector3 startBoxSize;
    private Vector3 startBoxCenter;

    // Needed while its sweep task is running
    public bool IsNeededNow => task != null && task.IsActive;

    void Awake()
    {
        task = GetComponentInParent<SweepTask>();
        startScale = transform.localScale;

        box = GetComponent<BoxCollider>();
        if (box != null)
        {
            startBoxSize = box.size;
            startBoxCenter = box.center;
        }
    }

    public void interact()
    {
        // No broom in hand (or broom already mid-swing): nothing happens
        if (!task.TrySweep())
            return;

        sweeps++;

        if (sweeps >= sweepsNeeded)
        {
            task.DirtCleaned();
            Destroy(gameObject);
            return;
        }

        // How big the spot is now (1 = as at the start)
        float size = 1f - (float)sweeps / sweepsNeeded;
        transform.localScale = startScale * size;

        // The collider grows back by the same amount, so in the world it stays as big as at the start
        if (box != null)
        {
            box.size = startBoxSize / size;
            box.center = startBoxCenter / size;
        }
    }
}
