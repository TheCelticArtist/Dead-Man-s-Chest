using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    private Camera cam;
    private Rigidbody rb;

    [Header("Look")]
    [SerializeField] private float lookSensitivity = 10f;

    [Tooltip("How many degrees the camera can look up")]
    [SerializeField, Range(0f, 89f)] private float maxLookUp = 85f;
    [Tooltip("How many degrees the camera can look down")]
    [SerializeField, Range(0f, 89f)] private float maxLookDown = 85f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    // Current up/down rotation of the camera, in degrees (negative = up, positive = down)
    private float pitch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();

        // Start from the camera's rotation in the scene (Unity gives 0..360, we want -180..180)
        float startX = cam.transform.localEulerAngles.x;
        pitch = startX > 180f ? startX - 360f : startX;
    }

    // Update is called once per frame
    void Update()
    {
        // While the game is paused the player doesn't move or look around
        if (PauseMenu.IsPaused)
            return;

        // Field of view from the options menu
        cam.fieldOfView = GameSettings.Get(Setting.FieldOfView);

        TakeInputs();
    }

    private void TakeInputs()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

        LookAround(lookInput);
        Move(moveInput);
    }

    private void LookAround(Vector2 input)
    {
        // Mouse sensitivity from the options menu multiplies the base sensitivity
        float timeScaledRotationSpeed = lookSensitivity * GameSettings.Get(Setting.MouseSensitivity) * Time.deltaTime;

        // Left/right: the whole body turns
        transform.Rotate(0f, input.x * timeScaledRotationSpeed, 0f, Space.Self);

        // Up/down: only the camera, kept between the two limits
        pitch = Mathf.Clamp(pitch - input.y * timeScaledRotationSpeed, -maxLookUp, maxLookDown);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move(Vector2 input)
    {
        Vector3 delta = (transform.right * input.x + transform.forward * input.y) * moveSpeed + Vector3.up * rb.linearVelocity.y;
        rb.linearVelocity = delta;
    }
}
