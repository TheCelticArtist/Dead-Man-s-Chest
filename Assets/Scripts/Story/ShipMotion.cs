using UnityEngine;

// Makes the player's view rock like on a ship at sea, all game long.
// Put it on an empty GameObject between the player and the camera:
// Character > ShipSway (this script) > Main Camera.
// Other scripts can make the ship lurch (the helm) or shake (cannon shots).
public class ShipMotion : MonoBehaviour
{
    [Header("Calm sea (always)")]
    [Tooltip("Degrees of rocking side to side")]
    [SerializeField] private float roll = 1.2f;
    [Tooltip("Degrees of rocking forward and back")]
    [SerializeField] private float pitch = 0.6f;
    [Tooltip("How much the view goes up and down, in meters")]
    [SerializeField] private float heave = 0.04f;
    [SerializeField] private float speed = 0.6f;

    [Header("Lurch (helm, rock)")]
    [Tooltip("Degrees of the big lean when the ship turns hard")]
    [SerializeField] private float lurchRoll = 7f;
    [Tooltip("Degrees of trembling during the lurch")]
    [SerializeField] private float lurchShake = 0.5f;

    [Header("Shake (cannon shots, hits)")]
    [Tooltip("Degrees of trembling")]
    [SerializeField] private float shakeStrength = 0.8f;

    private static ShipMotion instance;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private float lurchTime, lurchLength;
    private float shakeTime, shakeLength;

    void Awake()
    {
        instance = this;
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    // Any script can call these (nothing happens if there is no ShipMotion in the scene)
    public static void RockShip(float seconds)
    {
        if (instance != null)
            instance.Lurch(seconds);
    }

    public static void ShakeView(float seconds)
    {
        if (instance != null)
            instance.Shake(seconds);
    }

    // A big lean that slowly fades out (also callable from a UnityEvent)
    public void Lurch(float seconds)
    {
        lurchTime = 0f;
        lurchLength = seconds;
    }

    // A short trembling (also callable from a UnityEvent)
    public void Shake(float seconds)
    {
        shakeTime = 0f;
        shakeLength = seconds;
    }

    void Update()
    {
        // Calm sea: slow waves
        float time = Time.time * speed;
        float rollNow = Mathf.Sin(time) * roll;
        float pitchNow = Mathf.Sin(time * 0.7f + 1f) * pitch;
        float heaveNow = Mathf.Sin(time * 1.3f) * heave;
        float tremble = 0f;

        // Lurch: leans to one side, swings back, and fades out
        if (lurchTime < lurchLength)
        {
            lurchTime += Time.deltaTime;
            float fade = 1f - lurchTime / lurchLength;
            rollNow += Mathf.Sin(lurchTime * 2.2f) * lurchRoll * fade;
            pitchNow += Mathf.Sin(lurchTime * 1.7f) * lurchRoll * 0.3f * fade;
            tremble += lurchShake * fade;
        }

        // Shake: trembling that fades out
        if (shakeTime < shakeLength)
        {
            shakeTime += Time.deltaTime;
            tremble += shakeStrength * (1f - shakeTime / shakeLength);
        }

        // Trembling: small random movements (Perlin noise = smooth randomness)
        float noiseTime = Time.time * 25f;
        float shakeX = (Mathf.PerlinNoise(noiseTime, 0f) - 0.5f) * 2f * tremble;
        float shakeY = (Mathf.PerlinNoise(0f, noiseTime) - 0.5f) * 2f * tremble;

        transform.localRotation = startRotation * Quaternion.Euler(pitchNow + shakeX, shakeY, rollNow);
        transform.localPosition = startPosition + Vector3.up * heaveNow;
    }
}
