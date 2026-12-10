using UnityEngine;

// Put this on the menu camera: it rocks gently, like a boat on the waves.
public class BoatSway : MonoBehaviour
{
    [Tooltip("Degrees of rocking side to side")]
    [SerializeField] private float rollAngle = 2f;
    [Tooltip("Degrees of rocking forward and back")]
    [SerializeField] private float pitchAngle = 1f;
    [Tooltip("How much the camera goes up and down")]
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float speed = 0.5f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    void Update()
    {
        float time = Time.time * speed;

        float roll = Mathf.Sin(time) * rollAngle;
        float pitch = Mathf.Sin(time * 0.7f + 1f) * pitchAngle;
        float bob = Mathf.Sin(time * 1.3f) * bobHeight;

        transform.localRotation = startRotation * Quaternion.Euler(pitch, 0f, roll);
        transform.localPosition = startPosition + Vector3.up * bob;
    }
}
