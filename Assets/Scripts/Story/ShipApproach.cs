using UnityEngine;

// Put it on the enemy ship. When the ship is turned on, it comes out of the fog:
// it starts from Start Point and sails to where you placed it in the scene, slowing down at the end.
// Arrive() makes it reach its place in a few seconds, if it's still arriving.
// When Leave() is called, it sails away to Leave Point, back into the fog, and turns itself off.
// All the time it rocks on the waves.
public class ShipApproach : MonoBehaviour
{
    [Tooltip("Where the ship appears (far away, in the fog). Empty = it's already in place")]
    [SerializeField] private Transform startPoint;
    [Tooltip("Seconds to reach its place")]
    [SerializeField] private float duration = 20f;
    [Tooltip("Seconds to reach its place when Arrive() is called while it's still arriving")]
    [SerializeField] private float arriveTime = 3f;

    [Header("Leaving: call Leave() (e.g. from On Complete () of 11_Thoughts)")]
    [Tooltip("Where the ship goes when it leaves (far away, in the fog). Empty = back to Start Point")]
    [SerializeField] private Transform leavePoint;
    [Tooltip("Seconds to disappear in the fog")]
    [SerializeField] private float leaveDuration = 20f;

    [Header("Rocking on the waves")]
    [SerializeField] private float roll = 2f;
    [SerializeField] private float pitch = 1f;
    [SerializeField] private float heave = 0.3f;
    [SerializeField] private float speed = 0.5f;

    // Where you placed the ship in the scene
    private Vector3 endPosition;
    private Quaternion endRotation;

    // The trip it's making now (arriving or leaving)
    private Vector3 fromPosition;
    private Vector3 toPosition;
    private float tripTime;
    private float tripDuration;
    private bool leaving;

    void Awake()
    {
        endPosition = transform.position;
        endRotation = transform.rotation;
    }

    void OnEnable()
    {
        leaving = false;
        StartTrip(startPoint != null ? startPoint.position : endPosition, endPosition, duration);
        Move();
    }

    // If the ship is still arriving, it reaches its place in Arrive Time seconds
    // (e.g. from On Begin () of 11_Thoughts, so it stands still during the dialogue)
    public void Arrive()
    {
        if (leaving || !gameObject.activeInHierarchy || tripTime >= tripDuration)
            return;

        StartTrip(TripPosition(), endPosition, arriveTime);
    }

    // The ship sails away into the fog (also callable from a UnityEvent)
    public void Leave()
    {
        if (leaving || !gameObject.activeInHierarchy)
            return;

        // From where it is right now
        Vector3 here = TripPosition();
        leaving = true;

        Vector3 target = endPosition;
        if (leavePoint != null)
            target = leavePoint.position;
        else if (startPoint != null)
            target = startPoint.position;

        StartTrip(here, target, leaveDuration);
    }

    void Update()
    {
        tripTime += Time.deltaTime;
        Move();

        // Gone in the fog: turned off (its cannons stop too)
        if (leaving && tripTime >= tripDuration)
            gameObject.SetActive(false);
    }

    private void StartTrip(Vector3 from, Vector3 to, float seconds)
    {
        fromPosition = from;
        toPosition = to;
        tripDuration = seconds;
        tripTime = 0f;
    }

    // Where the ship is along its trip, without the waves
    private Vector3 TripPosition()
    {
        float k = tripDuration > 0f ? Mathf.Clamp01(tripTime / tripDuration) : 1f;

        // Arriving: slows down at the end. Leaving: starts slowly and speeds up.
        float eased = leaving ? k * k * k : 1f - (1f - k) * (1f - k) * (1f - k);
        return Vector3.Lerp(fromPosition, toPosition, eased);
    }

    private void Move()
    {
        Vector3 position = TripPosition();

        // Waves
        float wave = Time.time * speed;
        position += Vector3.up * Mathf.Sin(wave * 1.3f) * heave;
        Quaternion rocking = Quaternion.Euler(Mathf.Sin(wave * 0.7f + 1f) * pitch, 0f, Mathf.Sin(wave) * roll);

        transform.SetPositionAndRotation(position, endRotation * rocking);
    }
}
