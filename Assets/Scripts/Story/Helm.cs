using System.Collections;
using UnityEngine;

// The ship's helm. Steer() spins the wheel and makes the ship lurch.
// Put it on the Helm object and call Steer() from the On Used () of its TaskTarget.
public class Helm : MonoBehaviour
{
    [Tooltip("The wheel that spins (e.g. RUDDER_wheel)")]
    [SerializeField] private Transform wheel;
    [Tooltip("Axis the wheel turns around, in the wheel's own space (try X, Y or Z until it turns the right way)")]
    [SerializeField] private Vector3 axis = Vector3.forward;
    [Tooltip("How many full turns")]
    [SerializeField] private float turns = 1.5f;
    [Tooltip("Seconds the wheel takes to spin")]
    [SerializeField] private float duration = 2.5f;
    [Tooltip("Seconds the ship lurches (needs the ShipMotion on the player)")]
    [SerializeField] private float rockSeconds = 4f;

    private bool spinning;

    public void Steer()
    {
        if (!spinning)
            StartCoroutine(Spin());

        ShipMotion.RockShip(rockSeconds);
    }

    private IEnumerator Spin()
    {
        spinning = true;
        Quaternion startRotation = wheel.localRotation;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            // Fast at first, then it slows down
            float k = time / duration;
            float eased = 1f - (1f - k) * (1f - k);
            wheel.localRotation = startRotation * Quaternion.AngleAxis(360f * turns * eased, axis);
            yield return null;
        }

        wheel.localRotation = startRotation * Quaternion.AngleAxis(360f * turns, axis);
        spinning = false;
    }
}
