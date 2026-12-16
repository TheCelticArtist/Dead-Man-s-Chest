using System.Collections;
using UnityEngine;

// The ship's helm. Steer() spins the wheel and makes the ship lurch.
// Put it on the Helm object and call Steer() from the On Used () of its TaskTarget.
// The wheel turns around its own center, found from its mesh,
// even when the pivot of the model is somewhere else.
public class Helm : MonoBehaviour
{
    [Tooltip("The wheel that spins (e.g. RUDDER_wheel)")]
    [SerializeField] private Transform wheel;
    [Tooltip("Axis the wheel turns around, in the mesh's own space. 0,0,0 = found automatically (the thinnest side of the wheel)")]
    [SerializeField] private Vector3 axis = Vector3.zero;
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

        // Center and axis of the wheel, in the world
        Vector3 center;
        Vector3 worldAxis;
        MeshFilter mesh = wheel.GetComponentInChildren<MeshFilter>();

        if (mesh != null && mesh.sharedMesh != null)
        {
            // From the mesh: its middle, and its thinnest side as the axis
            Bounds bounds = mesh.sharedMesh.bounds;
            center = mesh.transform.TransformPoint(bounds.center);
            Vector3 localAxis = axis != Vector3.zero ? axis : ThinnestAxis(bounds.size);
            worldAxis = mesh.transform.TransformDirection(localAxis);
        }
        else
        {
            // No mesh found: turn around the wheel's own pivot
            center = wheel.position;
            worldAxis = wheel.TransformDirection(axis != Vector3.zero ? axis : Vector3.forward);
        }

        Vector3 startPosition = wheel.position;
        Quaternion startRotation = wheel.rotation;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            // Fast at first, then it slows down
            float k = time / duration;
            float eased = 1f - (1f - k) * (1f - k);

            // Every frame: from the start pose, turned by the angle of this moment
            wheel.SetPositionAndRotation(startPosition, startRotation);
            wheel.RotateAround(center, worldAxis, 360f * turns * eased);
            yield return null;
        }

        wheel.SetPositionAndRotation(startPosition, startRotation);
        wheel.RotateAround(center, worldAxis, 360f * turns);
        spinning = false;
    }

    // The axis along which the mesh is thinnest: for a wheel, the one it turns around
    private static Vector3 ThinnestAxis(Vector3 size)
    {
        if (size.x <= size.y && size.x <= size.z)
            return Vector3.right;

        if (size.y <= size.z)
            return Vector3.up;

        return Vector3.forward;
    }
}
