using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

// "Find land" task: the player picks up the spyglass, looks through it (interact key)
// and must keep the land in the middle of the view for a moment. Then the task is complete.
// The spyglass object needs a Collider and the Spyglass component.
public class SpyglassTask : Task
{
    [Header("Spyglass")]
    [Tooltip("Where the spyglass goes when it's in hand (an empty child of the Main Camera). Empty = in front of the camera")]
    [SerializeField] private Transform holdPoint;
    [Tooltip("Layer rendered only by the overlay camera, so the held spyglass never goes through objects")]
    [SerializeField] private string heldLayer = "HeldItem";
    [SerializeField] private InputActionReference interactAction;

    [Header("Looking through it")]
    [Tooltip("The full-screen image with the round lens (Canvas/SpyglassOverlay)")]
    [SerializeField] private GameObject overlay;
    [Tooltip("Optional post-processing Volume with the lens effects (distortion, chromatic aberration...)")]
    [SerializeField] private Volume lensVolume;
    [Tooltip("Field of view multiplier: 0.35 = about 3x zoom")]
    [SerializeField, Range(0.1f, 1f)] private float zoom = 0.35f;
    [Tooltip("Fog multiplier while looking: less fog, so the land can be spotted (1 = no change)")]
    [SerializeField, Range(0f, 1f)] private float fogWhileLooking = 0.5f;

    [Header("Sounds")]
    [Tooltip("AudioSource that plays the spyglass sounds (e.g. Character/SFX)")]
    [FormerlySerializedAs("raiseSound")]
    [SerializeField] private AudioSource soundSource;
    [Tooltip("When the player picks it up (empty = no sound)")]
    [SerializeField] private AudioClip pickUpClip;
    [Tooltip("When it's raised to the eye (empty = the clip of the AudioSource)")]
    [SerializeField] private AudioClip raiseClip;
    [Tooltip("When it's lowered (empty = no sound)")]
    [SerializeField] private AudioClip lowerClip;

    [Header("Land")]
    [Tooltip("The land to find (e.g. the Terrain): the middle of its model counts, not its pivot. Empty = the task ends after looking for a few seconds")]
    [SerializeField] private Transform land;
    [Tooltip("Degrees from the center of the view where the land counts as found")]
    [SerializeField] private float foundAngle = 4f;
    [Tooltip("Seconds the land must stay in the middle of the view")]
    [SerializeField] private float foundTime = 1.2f;

    [Header("Messages ({key} = interact key)")]
    [SerializeField] private string pickUpMessage = "I need my spyglass…";
    [SerializeField] private string lookMessage = "There must be land somewhere… I have to look through the spyglass.";

    // The task that is running right now (the Spyglass object asks it)
    public static SpyglassTask Current { get; private set; }

    private Spyglass spyglass;
    private bool isHolding;
    private bool isLooking;
    private bool isDone;
    private int pickUpFrame;
    private float onLandTime;
    private float normalFogDensity;

    // Where the spyglass was, to put it back at the end
    private Transform startParent;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;
    private int startLayer;

    public override void Begin()
    {
        Current = this;
        Objective.Show(pickUpMessage);

        // Missing fields: a message in the Console says what to fill in
        if (interactAction == null)
            Debug.LogWarning("SpyglassTask: Interact Action is empty, the spyglass can't be raised", this);
        if (land == null)
            Debug.LogWarning("SpyglassTask: Land is empty, the task will end after looking for a few seconds", this);
        if (FindFirstObjectByType<Spyglass>() == null)
            Debug.LogWarning("SpyglassTask: no object has the Spyglass component", this);
    }

    // Called by the Spyglass when the player interacts with it
    public void PickUp(Spyglass item)
    {
        if (isHolding || isDone)
            return;

        spyglass = item;
        isHolding = true;
        pickUpFrame = Time.frameCount;

        // Remember where it was
        Transform t = spyglass.transform;
        startParent = t.parent;
        startPosition = t.localPosition;
        startRotation = t.localRotation;
        startScale = t.localScale;
        startLayer = t.gameObject.layer;

        // In hand: no colliders (also the ones of its children), drawn by the overlay camera
        SetColliders(t, false);
        SetLayer(t, LayerMask.NameToLayer(heldLayer));
        if (holdPoint != null)
        {
            t.SetParent(holdPoint);
            t.localPosition = Vector3.zero;
        }
        else
        {
            // No hold point: a bit to the right and below the center of the view
            t.SetParent(Camera.main.transform);
            t.localPosition = new Vector3(0.25f, -0.2f, 0.5f);
        }

        t.localRotation = Quaternion.identity;

        PlaySound(pickUpClip);
        Objective.Show(lookMessage);
    }

    void Update()
    {
        if (!isHolding || isDone)
            return;

        if (PauseMenu.IsPaused || FirstPersonController.Locked || LetterPage.IsOpen)
            return;

        // Interact key: raise or lower the spyglass (not in the same frame it was picked up)
        if (interactAction != null && interactAction.action.WasPressedThisFrame() && Time.frameCount != pickUpFrame)
            SetLooking(!isLooking);

        if (!isLooking)
            return;

        if (land == null)
        {
            // No land set: it's found after looking around for a while
            onLandTime += Time.deltaTime;
            if (onLandTime >= foundTime + 3f)
                StartCoroutine(LandFound());

            return;
        }

        // Is the land in the middle of the view?
        Transform cam = Camera.main.transform;
        float angle = Vector3.Angle(cam.forward, LandCenter() - cam.position);

        if (angle < foundAngle)
            onLandTime += Time.deltaTime;
        else
            onLandTime = 0f;

        if (onLandTime >= foundTime)
            StartCoroutine(LandFound());
    }

    private void SetLooking(bool look)
    {
        isLooking = look;
        onLandTime = 0f;

        if (look)
        {
            normalFogDensity = RenderSettings.fogDensity;
            RenderSettings.fogDensity = normalFogDensity * fogWhileLooking;
        }
        else
        {
            RenderSettings.fogDensity = normalFogDensity;
        }

        if (overlay != null)
            overlay.SetActive(look);

        if (lensVolume != null)
            lensVolume.weight = look ? 1f : 0f;

        if (look)
            PlaySound(raiseClip != null ? raiseClip : (soundSource != null ? soundSource.clip : null));
        else
            PlaySound(lowerClip);

        FirstPersonController.ZoomFactor = look ? zoom : 1f;

        // The spyglass in hand would cover the view: hide it while looking through it
        spyglass.gameObject.SetActive(!look);
    }

    private IEnumerator LandFound()
    {
        isDone = true;

        // A moment to look at the land, then the spyglass goes down
        yield return new WaitForSeconds(0.8f);
        SetLooking(false);

        // Put the spyglass back where it was
        Transform t = spyglass.transform;
        t.SetParent(startParent);
        t.localPosition = startPosition;
        t.localRotation = startRotation;
        t.localScale = startScale;
        SetLayer(t, startLayer);
        SetColliders(t, true);

        isHolding = false;
        Current = null;
        Objective.Hide();
        Complete();
    }

    void OnDisable()
    {
        // Leaving the scene while looking: no zoom left behind
        if (isLooking)
            FirstPersonController.ZoomFactor = 1f;
    }

    private void PlaySound(AudioClip clip)
    {
        if (soundSource != null && clip != null)
            soundSource.PlayOneShot(clip);
    }

    // The middle of the land's model (a Terrain's pivot is a corner, not its middle)
    private Vector3 LandCenter()
    {
        Renderer[] renderers = land.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer part in renderers)
                bounds.Encapsulate(part.bounds);
            return bounds.center;
        }

        // A Terrain has no Renderer, but its collider has the right size
        Collider shape = land.GetComponentInChildren<Collider>();
        if (shape != null)
            return shape.bounds.center;

        return land.position;
    }

    private static void SetColliders(Transform root, bool enabled)
    {
        foreach (Collider part in root.GetComponentsInChildren<Collider>(true))
            part.enabled = enabled;
    }

    private static void SetLayer(Transform root, int layer)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            child.gameObject.layer = layer;
    }
}
