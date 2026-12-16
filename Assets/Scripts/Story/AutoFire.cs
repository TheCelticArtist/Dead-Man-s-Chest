using System.Collections;
using UnityEngine;

// Fires cannons by itself every few seconds, as long as this GameObject is active
// (e.g. the enemy ship shooting at us). Turn the GameObject on to start, off to stop.
public class AutoFire : MonoBehaviour
{
    [Tooltip("The cannons that fire (one at random each time)")]
    [SerializeField] private CannonShot[] cannons;
    [Tooltip("Seconds before the first shot")]
    [SerializeField] private float firstDelay = 3f;
    [Tooltip("Seconds between two shots: a random time between these two")]
    [SerializeField] private float minDelay = 3f;
    [SerializeField] private float maxDelay = 6f;

    void OnEnable()
    {
        StartCoroutine(FireLoop());
    }

    // Coroutines stop by themselves when the GameObject is turned off
    private IEnumerator FireLoop()
    {
        yield return new WaitForSeconds(firstDelay);

        while (true)
        {
            if (cannons.Length > 0)
                cannons[Random.Range(0, cannons.Length)].Fire();

            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }
}
