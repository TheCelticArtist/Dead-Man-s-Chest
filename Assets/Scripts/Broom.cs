using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

// The broom. If the player interacts with it while the SweepTask is active,
// it attaches to the hold point in front of the camera. Swing() plays a sweep stroke.
public class Broom : MonoBehaviour, Interactable, TaskRelevant
{
    [SerializeField] private SweepTask task;
    [SerializeField] private Transform holdPoint;

    [Tooltip("Layer rendered only by the overlay camera, so the held broom never goes through objects")]
    [SerializeField] private string heldLayer = "HeldItem";

    [Header("Swing")]
    [SerializeField] private float swingAngle = 30f;
    [SerializeField] private float swingDuration = 0.4f;
    [SerializeField] private Vector3 swingAxis = Vector3.forward;

    [Header("Sounds")]
    [Tooltip("AudioSource that plays the broom sounds (e.g. Character/SFX)")]
    [FormerlySerializedAs("sweepSound")]
    [SerializeField] private AudioSource soundSource;
    [Tooltip("When the player picks it up (empty = no sound)")]
    [SerializeField] private AudioClip pickUpClip;
    [Tooltip("Sweep sounds: one at random at each stroke. Empty = the clip of the AudioSource")]
    [SerializeField] private AudioClip[] sweepClips;

    private bool isHeld;
    private bool isSwinging;

    // Needed only while the sweep task is running and the broom is still to be picked up
    public bool IsNeededNow => !isHeld && task != null && task.IsActive;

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

        PlaySound(pickUpClip);
        task.BroomTaken();
    }

    // Starts a sweep stroke. Returns false if a stroke is already playing.
    public bool Swing()
    {
        if (isSwinging)
            return false;

        // One sweep sound at random (or the AudioSource's own clip)
        AudioClip clip = null;
        if (sweepClips != null && sweepClips.Length > 0)
            clip = sweepClips[Random.Range(0, sweepClips.Length)];
        else if (soundSource != null)
            clip = soundSource.clip;

        PlaySound(clip);

        StartCoroutine(SwingRoutine());
        return true;
    }

    private void PlaySound(AudioClip clip)
    {
        if (soundSource != null && clip != null)
            soundSource.PlayOneShot(clip);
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
