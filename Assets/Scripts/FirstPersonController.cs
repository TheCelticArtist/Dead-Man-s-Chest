using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    private Camera cam;
    private Rigidbody rb;
    
    [Header("Look")]
    [SerializeField] private float lookSensitivity = 10f;

    [SerializeField, Range(1, 90)] private float xRotationLowerLimit = -45f;
    [SerializeField, Range(270, 359)] private float xRotationUpperLimit = 320f;
    
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        TakeInputs();
    }

    private void TakeInputs()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        
        LookAround(lookInput);
        Move(moveInput);
    }

    //TODO fix rotation clamping
    private void LookAround(Vector2 input)
    {
        float timeScaledRotationSpeed = lookSensitivity * Time.deltaTime;

        transform.Rotate(timeScaledRotationSpeed * new Vector3(0f, input.x, 0f), Space.Self);
        cam.transform.Rotate(timeScaledRotationSpeed * new Vector3(-input.y, 0f, 0f), Space.Self);
        
        ClampCameraRotation();
    }

    //Camera x rotation clamping
    private void ClampCameraRotation()
    {
        Vector3 camEuler = cam.transform.eulerAngles;
        Debug.Log(camEuler);
        
        
        if (camEuler.x < 360 && camEuler.x >= 270) // Limit when looking up
            cam.transform.eulerAngles = new Vector3(Mathf.Clamp(camEuler.x, xRotationUpperLimit, 359.99f), camEuler.y, 0);
        else // Limit when looking down
            cam.transform.eulerAngles = new Vector3(Mathf.Clamp(camEuler.x, 0f, xRotationLowerLimit), camEuler.y, 0);
        
    }
    
    private void Move(Vector2 input)
    {
        Vector3 delta = (transform.right * input.x + transform.forward * input.y) * moveSpeed + Vector3.up * rb.linearVelocity.y;
        rb.linearVelocity = delta;
    }
}
