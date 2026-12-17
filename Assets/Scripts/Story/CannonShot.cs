using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A cannon that fires a cannonball at a target: sound, flash, smoke and recoil,
// the ball flies in an arc, then splash/explosion where it lands.
// Put it on an empty GameObject at the mouth of the cannon and call Fire()
// (from the On Used () of the cannon's TaskTarget, or from an AutoFire).
public class CannonShot : MonoBehaviour
{
    [Tooltip("The cannonball prefab (e.g. made from CANNONBALL.fbx)")]
    [SerializeField] private GameObject ballPrefab;
    [Tooltip("Where the ball lands (e.g. an empty on the enemy ship, or in the water next to our ship)")]
    [SerializeField] private Transform target;
    [Tooltip("Random distance from the target, so the shots don't all land in the same spot")]
    [SerializeField] private float spread = 0f;
    [Tooltip("Seconds the ball flies")]
    [SerializeField] private float flightTime = 1.5f;
    [Tooltip("How high the arc goes, in meters")]
    [SerializeField] private float arcHeight = 6f;

    [Header("Fire")]
    [Tooltip("AudioSource that plays the shots (Output: Effects; for a far cannon, Spatial Blend 1)")]
    [SerializeField] private AudioSource fireSound;
    [Tooltip("Shot sounds: one at random at each shot. Empty = the clip of the AudioSource")]
    [SerializeField] private AudioClip[] fireClips;
    [Tooltip("Turned on for an instant when firing (e.g. an orange Point Light with a bright flash sprite inside)")]
    [SerializeField] private GameObject muzzleFlash;
    [Tooltip("Seconds the flash stays on")]
    [SerializeField] private float flashTime = 0.12f;
    [Tooltip("Optional smoke")]
    [SerializeField] private ParticleSystem smoke;
    [Tooltip("The part of the cannon that kicks back (e.g. its Mesh)")]
    [SerializeField] private Transform recoil;
    [SerializeField] private float recoilDistance = 0.4f;
    [Tooltip("Seconds the player's view shakes when firing (0 = no shake)")]
    [SerializeField] private float shakeOnFire = 0f;

    [Header("Impact")]
    [Tooltip("Prefab created where the ball lands (e.g. a splash or an explosion)")]
    [SerializeField] private GameObject impactEffect;
    [Tooltip("Impact sounds: one at random where each ball lands (empty = no sound)")]
    [SerializeField] private AudioClip[] impactClips;
    [SerializeField, Range(0f, 1f)] private float impactVolume = 1f;
    [Tooltip("Seconds the player's view shakes when the ball lands (for shots hitting our ship)")]
    [SerializeField] private float shakeOnImpact = 0f;

    private readonly List<GameObject> flyingBalls = new List<GameObject>();
    private Vector3 recoilHome;
    private bool recoiling;

    void Awake()
    {
        if (recoil != null)
            recoilHome = recoil.localPosition;
    }

    // Flash and smoke wait for the shot, even if in the Inspector they were left on
    // (or with Play On Awake / Looping on)
    void Start()
    {
        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);

        if (smoke != null)
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void OnDisable()
    {
        // Turned off mid-flight: no balls left hanging in the air
        foreach (GameObject ball in flyingBalls)
        {
            if (ball != null)
                Destroy(ball);
        }

        flyingBalls.Clear();
        recoiling = false;

        if (recoil != null)
            recoil.localPosition = recoilHome;
    }

    public void Fire()
    {
        // PlayOneShot: a new shot doesn't cut the sound of the one before
        if (fireSound != null)
        {
            AudioClip clip = RandomClip(fireClips);
            if (clip == null)
                clip = fireSound.clip;

            if (clip != null)
                fireSound.PlayOneShot(clip);
        }

        if (smoke != null)
        {
            // From the beginning, also if the last puff is still in the air
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            smoke.Play(true);
        }

        if (muzzleFlash != null)
            StartCoroutine(Flash());

        if (recoil != null && !recoiling)
            StartCoroutine(Recoil());

        if (shakeOnFire > 0f)
            ShipMotion.ShakeView(shakeOnFire);

        if (ballPrefab != null && target != null)
            StartCoroutine(Fly());
    }

    private IEnumerator Flash()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(flashTime);
        muzzleFlash.SetActive(false);
    }

    private IEnumerator Recoil()
    {
        recoiling = true;

        // Backwards = opposite to where this point fires, in the space of the recoiling part
        Vector3 backDirection = -transform.forward;
        if (recoil.parent != null)
            backDirection = recoil.parent.InverseTransformDirection(backDirection);

        Vector3 back = recoilHome + backDirection * recoilDistance;

        // Kicks back fast...
        for (float time = 0f; time < 0.08f; time += Time.deltaTime)
        {
            recoil.localPosition = Vector3.Lerp(recoilHome, back, time / 0.08f);
            yield return null;
        }

        // ...and slowly comes back
        for (float time = 0f; time < 0.7f; time += Time.deltaTime)
        {
            recoil.localPosition = Vector3.Lerp(back, recoilHome, Mathf.SmoothStep(0f, 1f, time / 0.7f));
            yield return null;
        }

        recoil.localPosition = recoilHome;
        recoiling = false;
    }

    private IEnumerator Fly()
    {
        // Random landing spot around the target (only horizontally)
        Vector2 random = Random.insideUnitCircle * spread;
        Vector3 offset = new Vector3(random.x, 0f, random.y);

        Vector3 start = transform.position;
        GameObject ball = Instantiate(ballPrefab, start, Quaternion.identity);
        flyingBalls.Add(ball);

        for (float time = 0f; time < flightTime; time += Time.deltaTime)
        {
            float k = time / flightTime;

            // The target may move (the enemy ship rocks): aim at where it is now
            Vector3 end = target.position + offset;
            ball.transform.position = Vector3.Lerp(start, end, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * arcHeight;
            yield return null;
        }

        Vector3 landing = target.position + offset;
        flyingBalls.Remove(ball);
        Destroy(ball);

        if (impactEffect != null)
            Destroy(Instantiate(impactEffect, landing, Quaternion.identity), 5f);

        AudioClip impactClip = RandomClip(impactClips);
        if (impactClip != null)
            PlayAt(impactClip, landing);

        if (shakeOnImpact > 0f)
            ShipMotion.ShakeView(shakeOnImpact);
    }

    // One clip at random from a list (null if the list is empty)
    private static AudioClip RandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
            return null;

        return clips[Random.Range(0, clips.Length)];
    }

    // Plays a sound at a point of the world, through the same mixer group as the shot
    private void PlayAt(AudioClip clip, Vector3 position)
    {
        GameObject soundObject = new GameObject("CannonImpactSound");
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = impactVolume;
        source.spatialBlend = 1f;
        source.minDistance = 15f;
        source.maxDistance = 600f;

        if (fireSound != null)
            source.outputAudioMixerGroup = fireSound.outputAudioMixerGroup;

        source.Play();
        Destroy(soundObject, clip.length + 0.1f);
    }
}
