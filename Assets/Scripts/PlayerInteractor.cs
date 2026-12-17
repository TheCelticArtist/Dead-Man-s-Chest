using UnityEngine;
using UnityEngine.InputSystem;

// Put this on the Player. Every frame it checks what the camera is looking at;
// when the interact button is pressed, it calls interact() on that Interactable.
// If the object isn't part of the current task (see TaskRelevant), the captain says Not Needed Line instead.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactAction;

    [Header("Objects not needed now")]
    [Tooltip("What the captain says when he tries to use an object that isn't part of the current task. Empty = he says nothing")]
    [TextArea] [SerializeField] private string notNeededLine = "That's not what I need right now. I should look around more carefully.";
    [SerializeField] private AudioClip notNeededVoice;
    [Range(0f, 1f)] [SerializeField] private float notNeededVolume = 1f;

    // What the camera is looking at, within reach (null = nothing usable). The Crosshair reads it.
    public static Interactable Target { get; private set; }

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void OnDisable()
    {
        Target = null;
    }

    void Update()
    {
        // No interactions while the game is paused, during a cutscene or while a page is open
        if (PauseMenu.IsPaused || FirstPersonController.Locked || LetterPage.IsOpen)
        {
            Target = null;
            return;
        }

        Target = FindTarget();

        if (Target == null || !interactAction.action.WasPressedThisFrame())
            return;

        Component obj = (Component)Target;

        if (!IsNeededNow(obj))
        {
            SayNotNeeded();
            return;
        }

        // Every Interactable on that object reacts (e.g. a TaskTarget and a Spyglass on the same spyglass)
        foreach (Interactable interactable in obj.GetComponents<Interactable>())
            interactable.interact();
    }

    // Returns the Interactable in front of the camera, or null
    private Interactable FindTarget()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        // Ignore triggers: the ReachTask areas must not block the ray
        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return null;

        // The Interactable can be on the collider's GameObject or on one of its parents
        // (e.g. a sail made of several meshes, each with its own Mesh Collider)
        return hit.collider.GetComponentInParent<Interactable>();
    }

    // Not needed = every Interactable on the object says so. One that doesn't say anything counts as needed.
    private static bool IsNeededNow(Component obj)
    {
        foreach (Interactable interactable in obj.GetComponents<Interactable>())
        {
            if (!(interactable is TaskRelevant relevant) || relevant.IsNeededNow)
                return true;
        }
        return false;
    }

    private void SayNotNeeded()
    {
        // Never over another line: a line of the story, or this same one still on screen
        if (string.IsNullOrEmpty(notNeededLine) || Subtitles.IsShowing)
            return;

        Subtitles.Say(notNeededLine, notNeededVoice, notNeededVolume);
    }
}
