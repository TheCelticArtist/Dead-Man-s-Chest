using System.Collections;
using UnityEngine;

// The broom. If the player interacts with it while the SweepTask is active,
// it attaches to the hold point in front of the camera. Swing() plays a sweep stroke.
public class Broom : MonoBehaviour, Interactable
{
    [SerializeField] private SweepTask task;
    [SerializeField] private Transform holdPoint;

    [Tooltip("Layer rendered only by the overlay camera, so the held broom never goes through objects")]
    [SerializeField] private string heldLayer = "HeldItem";

    [Header("Swing")]
    [SerializeField] private float swingAngle = 30f;
    [SerializeField] private float swingDuration = 0.4f;
    [SerializeField] private Vector3 swingAxis = Vector3.forward;
    [SerializeField] private AudioSource sweepSound;

    private bool isHeld;
    private bool isSwinging;

    public void interact()
    {
        // Can be picked up only once, and only while the sweep task is active
        if (isHeld || !task.IsActive)
            return;

        isHeld = true;

        // Disable the collider so the held broom doesn't block the player's raycast
        GetComponent<Collider>().enabled = false;

        // Move the broom and all its children to the held layer:
        // the overlay camera draws it on top of everything
        int layer = LayerMask.NameToLayer(heldLayer);
        foreach (Transform child in GetComponentsInChildren<Transform>())
            child.gameObject.layer = layer;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        task.BroomTaken();
    }

    // Starts a sweep stroke. Returns false if a stroke is already playing.
    public bool Swing()
    {
        if (isSwinging)
            return false;

        if (sweepSound != null)
            sweepSound.Play();

        StartCoroutine(SwingRoutine());
        return true;
    }

    private IEnumerator SwingRoutine()
    {
        isSwinging = true;
        float time = 0f;

        while (time < swingDuration)
        {
            time += Time.deltaTime;

            // Goes to one side, then the other, then back to the center
            float angle = Mathf.Sin(time / swingDuration * Mathf.PI * 2f) * swingAngle;
            transform.localRotation = Quaternion.AngleAxis(angle, swingAxis);

            yield return null;
        }

        transform.localRotation = Quaternion.identity;
        isSwinging = false;
    }
}