using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    // True during the cutscenes: the player doesn't move or look around
    public static bool Locked;

    // Zoom (e.g. the spyglass): multiplies the field of view and the look speed. 1 = no zoom.
    public static float ZoomFactor = 1f;

    private Camera cam;
    private Rigidbody rb;

    private Vector2 lookInput;
    private Vector2 moveInput;

    [Header("Inputs Smoothness")]
    [SerializeField] private SmoothedAxis horizontalAxis = new SmoothedAxis();
    [SerializeField] private SmoothedAxis verticalAxis   = new SmoothedAxis();
    private float horizontalValue, verticalValue;

    [Header("Look")]
    [SerializeField] private float lookSensitivity = 10f;

    [Tooltip("How many degrees the camera can look up")]
    [SerializeField, Range(0f, 89f)] private float maxLookUp = 85f;
    [Tooltip("How many degrees the camera can look down")]
    [SerializeField, Range(0f, 89f)] private float maxLookDown = 85f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    // Current up/down rotation of the camera, in degrees (negative = up, positive = down)
    private float pitch;

    // Awake (instead of Start): the GameManager may call MoveTo() before our Start
    void Awake()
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

        // Field of view from the options menu (narrower when zooming)
        cam.fieldOfView = GameSettings.Get(Setting.FieldOfView) * ZoomFactor;

        // During a cutscene the player stands still (FixedUpdate moves him with 0 input)
        if (Locked)
        {
            StopInputs();
            return;
        }

        TakeInputs();
        LookAround(lookInput);
    }

    private void FixedUpdate()
    {
        Move(new Vector2(horizontalValue, verticalValue));
    }

    // Puts the player on a point (used when a save is loaded)
    public void MoveTo(Transform point)
    {
        transform.SetPositionAndRotation(point.position, Quaternion.Euler(0f, point.eulerAngles.y, 0f));
        rb.position = point.position;
        rb.linearVelocity = Vector3.zero;
        StopInputs();

        pitch = 0f;
        cam.transform.localRotation = Quaternion.identity;
    }

    //Called in Update() to set input values
    private void TakeInputs()
    {
        lookInput = lookAction.action.ReadValue<Vector2>();
        moveInput = moveAction.action.ReadValue<Vector2>();
        horizontalValue = horizontalAxis.Tick(moveInput.x, Time.deltaTime);       // like GetAxis
        verticalValue = verticalAxis.Tick(moveInput.y, Time.deltaTime);
    }

    // No movement: the player stops at once (used by cutscenes and MoveTo)
    private void StopInputs()
    {
        horizontalAxis.Reset();
        verticalAxis.Reset();
        horizontalValue = 0f;
        verticalValue = 0f;
    }

    private void LookAround(Vector2 input)
    {
        // Mouse sensitivity from the options menu multiplies the base sensitivity.
        // When zooming the view turns slower, so aiming stays precise.
        float timeScaledRotationSpeed = lookSensitivity * GameSettings.Get(Setting.MouseSensitivity) * ZoomFactor * Time.deltaTime;

        // Left/right: the whole body turns
        transform.Rotate(0f, input.x * timeScaledRotationSpeed, 0f, Space.Self);

        // Up/down: only the camera, kept between the two limits
        pitch = Mathf.Clamp(pitch - input.y * timeScaledRotationSpeed, -maxLookUp, maxLookDown);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // Called in FixedUpdate() to use physics system
    private void Move(Vector2 input)
    {
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 moveDirection = transform.right * input.x + transform.forward * input.y;

        // Work on horizontal velocity only, so gravity acts separately
        Vector3 horizontal = moveDirection * moveSpeed;

        rb.linearVelocity = new Vector3(horizontal.x, rb.linearVelocity.y, horizontal.z);
    }
}
