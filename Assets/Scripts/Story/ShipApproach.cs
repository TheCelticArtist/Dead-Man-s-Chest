using UnityEngine;

// Put it on the enemy ship. When the ship is turned on, it comes out of the fog:
// it starts from Start Point and sails to where you placed it in the scene, slowing down at the end.
// Then it keeps rocking on the waves.
public class ShipApproach : MonoBehaviour
{
    [Tooltip("Where the ship appears (far away, in the fog). Empty = it's already in place")]
    [SerializeField] private Transform startPoint;
    [Tooltip("Seconds to reach its place")]
    [SerializeField] private float duration = 20f;

    [Header("Rocking on the waves")]
    [SerializeField] private float roll = 2f;
    [SerializeField] private float pitch = 1f;
    [SerializeField] private float heave = 0.3f;
    [SerializeField] private float speed = 0.5f;

    private Vector3 endPosition;
    private Quaternion endRotation;
    private Vector3 startPosition;
    private float time;

    void Awake()
    {
        // Where you placed the ship in the scene is where it arrives
        endPosition = transform.position;
        endRotation = transform.rotation;
    }

    void OnEnable()
    {
        time = 0f;
        startPosition = startPoint != null ? startPoint.position : endPosition;
        Move();
    }

    void Update()
    {
        time += Time.deltaTime;
        Move();
    }

    private void Move()
    {
        // 0 = at the start point, 1 = arrived. Slows down at the end.
        float k = duration > 0f ? Mathf.Clamp01(time / duration) : 1f;
        float eased = 1f - (1f - k) * (1f - k) * (1f - k);
        Vector3 position = Vector3.Lerp(startPosition, endPosition, eased);

        // Waves
        float wave = Time.time * speed;
        position += Vector3.up * Mathf.Sin(wave * 1.3f) * heave;
        Quaternion rocking = Quaternion.Euler(Mathf.Sin(wave * 0.7f + 1f) * pitch, 0f, Mathf.Sin(wave) * roll);

        transform.SetPositionAndRotation(position, endRotation * rocking);
    }
}
