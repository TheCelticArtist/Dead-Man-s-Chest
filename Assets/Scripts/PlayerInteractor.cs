using UnityEngine;
using UnityEngine.InputSystem;

// Put this on the Player. When the interact button is pressed, it checks what the camera
// is looking at and, if it's an Interactable, calls interact() on it.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactAction;

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        // No interactions while the game is paused
        if (PauseMenu.IsPaused)
            return;

        if (!interactAction.action.WasPressedThisFrame())
            return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            // The collider must be on the same GameObject as the Interactable script
            if (hit.collider.TryGetComponent(out Interactable interactable))
                interactable.interact();
        }
    }
}
