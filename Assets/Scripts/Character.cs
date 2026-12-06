using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    private Camera cam;
    private Rigidbody rb;
    
    [Header("Look")]
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField, Range(-90, 90)] private float xRotationLowerLimit = -45, xRotationUpperLimit = 60;
    
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    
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
        Vector3 rotationDelta = new Vector3(-input.y, input.x, 0) * (lookSensitivity * Time.deltaTime);
        //cam.transform.eulerAngles += rotationDelta;
        
        float timeScaledRotationSpeed = lookSensitivity* Time.deltaTime;

        transform.Rotate(timeScaledRotationSpeed * new Vector3(0f, input.x, 0f), Space.Self);
        cam.transform.Rotate(timeScaledRotationSpeed * new Vector3(-input.y, 0f, 0f), Space.Self);
        
        
        // X rotation clamping
        Vector3 camEuler = cam.transform.eulerAngles;
        //Debug.Log(camEuler);
        
        if (camEuler.x < 360 && camEuler.x >= 270) // Limit when looking up
            cam.transform.eulerAngles = new Vector3(Mathf.Clamp(camEuler.x, xRotationUpperLimit, 359.99f), camEuler.y, camEuler.z);
        else // Limit when looking down
            cam.transform.eulerAngles = new Vector3(Mathf.Clamp(camEuler.x, 0f, xRotationLowerLimit), camEuler.y, camEuler.z);
        //cam.transform.eulerAngles = new Vector3(Mathf.Clamp(cam.transform.eulerAngles.x, xRotationLowerLimit, xRotationUpperLimit), cam.transform.eulerAngles.y, cam.transform.eulerAngles.z);
    }
    
    private void Move(Vector2 input)
    {
        Vector3 delta = (transform.right * input.x + transform.forward * input.y) * moveSpeed + Vector3.up * rb.linearVelocity.y;
        rb.linearVelocity = delta;
    }
}
