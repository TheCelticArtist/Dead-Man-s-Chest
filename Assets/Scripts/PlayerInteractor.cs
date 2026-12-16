using UnityEngine;
using UnityEngine.InputSystem;

// Put this on the Player. Every frame it checks what the camera is looking at;
// when the interact button is pressed, it calls interact() on that Interactable.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactAction;

    // What the camera is looking at, within reach (null = nothing usable). The Crosshair reads it.
    public static Interactable Target { get; private set; }

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    void OnDisable()
    {
        Target = null;
    }

    // Update is called once per frame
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

        // Every Interactable on that object reacts (e.g. a TaskTarget and a Spyglass on the same spyglass):
        // the ones that aren't waited for by a task just do nothing
        foreach (Interactable interactable in ((Component)Target).GetComponents<Interactable>())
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
}
