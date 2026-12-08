using UnityEngine;

// A spot of dirt/leaves on the floor. It must be a child of the SweepTask GameObject.
// Look at it with the broom in hand and press interact: it shrinks at each stroke,
// then disappears.
public class DirtSpot : MonoBehaviour, Interactable
{
    [SerializeField] private int sweepsNeeded = 3;

    private SweepTask task;
    private int sweeps;
    private Vector3 startScale;

    void Awake()
    {
        task = GetComponentInParent<SweepTask>();
        startScale = transform.localScale;
    }

    public void interact()
    {
        // No broom in hand (or broom already mid-swing): nothing happens
        if (!task.TrySweep())
            return;

        sweeps++;
        transform.localScale = startScale * (1f - (float)sweeps / sweepsNeeded);

        if (sweeps >= sweepsNeeded)
        {
            task.DirtCleaned();
            Destroy(gameObject);
        }
    }
}