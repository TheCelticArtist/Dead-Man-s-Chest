using UnityEngine;
using UnityEngine.InputSystem;

// First person controller that doesn't use physics forces.
// Every frame the input becomes a movement vector, and the vector is checked against the colliders of the
// world with capsule casts ("collide and slide"): when it hits something the player stops at the contact,
// and the rest of the vector slides along the surface that was hit.
// A probe under the feet finds the ground and its contact point. On a walkable slope the vector follows the
// slope (same speed up and down, no bouncing down ramps); a slope steeper than Max Slope works like a wall.
// Steps up to Step Height are climbed by walking into them. Gravity acts only when the feet are off the ground.
// Needs a vertical Capsule Collider on this object. A Rigidbody, if there is one, is made kinematic:
// it's kept only so the ReachTask triggers still detect the player.
[RequireComponent(typeof(CapsuleCollider))]
public class FirstPersonController : MonoBehaviour
{
    // True during the cutscenes: the player doesn't move or look around
    public static bool Locked;

    // Zoom (e.g. the spyglass): multiplies the field of view and the look speed. 1 = no zoom.
    public static float ZoomFactor = 1f;

    [Header("Inputs Smoothness")]
    [SerializeField] private SmoothedAxis horizontalAxis = new SmoothedAxis();
    [SerializeField] private SmoothedAxis verticalAxis   = new SmoothedAxis();

    [Header("Look")]
    [SerializeField] private float lookSensitivity = 10f;

    [Tooltip("How many degrees the camera can look up")]
    [SerializeField, Range(0f, 89f)] private float maxLookUp = 85f;
    [Tooltip("How many degrees the camera can look down")]
    [SerializeField, Range(0f, 89f)] private float maxLookDown = 85f;

    [Header("Movement")]
    [Tooltip("Walking speed, in world units per second")]
    [SerializeField] private float moveSpeed = 6f;

    [Tooltip("Downward acceleration when the feet don't touch the ground, in world units per second²")]
    [SerializeField] private float gravity = 20f;

    [Tooltip("Steepest slope the player can walk on, in degrees. Steeper surfaces stop him like walls")]
    [SerializeField, Range(0f, 89f)] private float maxSlope = 45f;

    [Tooltip("Highest step climbed by walking into it. In the player's own units: it grows if the Character is scaled up")]
    [SerializeField] private float stepHeight = 0.35f;

    [Tooltip("How far under the feet the ground still holds the player, so he stays on slopes and stairs going down. In the player's own units")]
    [SerializeField] private float groundSnap = 0.3f;

    [Tooltip("Small gap kept between the capsule and the colliders, so it never sinks into them (world units)")]
    [SerializeField] private float skinWidth = 0.02f;

    [Tooltip("Layers that block the player. HeldItem is always left out")]
    [SerializeField] private LayerMask collisionMask = ~((1 << 2) | (1 << 5) | (1 << 6));   // not Ignore Raycast, UI, HeldItem

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    // Is the player standing on walkable ground? (e.g. for footsteps)
    public bool IsGrounded => grounded;

    private Camera cam;
    private CapsuleCollider capsule;

    private Vector2 lookInput;
    private Vector2 moveInput;
    private float horizontalValue, verticalValue;

    // Current up/down rotation of the camera, in degrees (negative = up, positive = down)
    private float pitch;

    // Capsule in world units (follows the scale of the Character)
    private float radius;
    private float halfSegment;
    private Vector3 centerOffset;

    // Ground under the feet
    private bool grounded;
    private bool groundBelow;
    private float groundGap;
    private Vector3 groundPoint;
    private Vector3 groundNormal = Vector3.up;

    private float verticalSpeed;

    private readonly RaycastHit[] hits = new RaycastHit[16];
    private readonly Collider[] overlaps = new Collider[16];

    // Awake (instead of Start): the GameManager may call MoveTo() before our Start
    void Awake()
    {
        cam = Camera.main;
        capsule = GetComponent<CapsuleCollider>();

        // No physics forces: the Rigidbody only stays for the triggers
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.None;
        }

        // The held broom and spyglass must never block the player
        int held = LayerMask.NameToLayer("HeldItem");
        if (held >= 0)
            collisionMask &= ~(1 << held);

        // Start from the camera's rotation in the scene (Unity gives 0..360, we want -180..180)
        float startX = cam.transform.localEulerAngles.x;
        pitch = startX > 180f ? startX - 360f : startX;
    }

    void Update()
    {
        // While the game is paused the player doesn't move or look around
        if (PauseMenu.IsPaused)
            return;

        // Field of view from the options menu (narrower when zooming)
        cam.fieldOfView = GameSettings.Get(Setting.FieldOfView) * ZoomFactor;

        // During a cutscene the player stands still, but gravity and the ground still act on him
        if (Locked)
        {
            StopInputs();
        }
        else
        {
            TakeInputs();
            LookAround(lookInput);
        }

        Move(new Vector2(horizontalValue, verticalValue), Mathf.Min(Time.deltaTime, 0.1f));
    }

    // Puts the player on a point (used when a save is loaded)
    public void MoveTo(Transform point)
    {
        transform.SetPositionAndRotation(point.position, Quaternion.Euler(0f, point.eulerAngles.y, 0f));
        Physics.SyncTransforms();

        verticalSpeed = 0f;
        grounded = false;
        StopInputs();

        pitch = 0f;
        cam.transform.localRotation = Quaternion.identity;
    }

    // Called in Update() to set input values
    private void TakeInputs()
    {
        lookInput = lookAction.action.ReadValue<Vector2>();
        moveInput = moveAction.action.ReadValue<Vector2>();
        horizontalValue = horizontalAxis.Tick(moveInput.x, Time.deltaTime);       // like GetAxis
        verticalValue = verticalAxis.Tick(moveInput.y, Time.deltaTime);
    }

    // No movement: the player stops at once (used by cutscenes and MoveTo)
    private void StopInputs()
    {
        horizontalAxis.Reset();
        verticalAxis.Reset();
        horizontalValue = 0f;
        verticalValue = 0f;
    }

    private void LookAround(Vector2 input)
    {
        // Mouse sensitivity from the options menu multiplies the base sensitivity.
        // When zooming the view turns slower, so aiming stays precise.
        float timeScaledRotationSpeed = lookSensitivity * GameSettings.Get(Setting.MouseSensitivity) * ZoomFactor * Time.deltaTime;

        // Left/right: the whole body turns
        transform.Rotate(0f, input.x * timeScaledRotationSpeed, 0f, Space.Self);

        // Up/down: only the camera, kept between the two limits
        pitch = Mathf.Clamp(pitch - input.y * timeScaledRotationSpeed, -maxLookUp, maxLookDown);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // ---------------- movement ----------------

    private void Move(Vector2 input, float dt)
    {
        UpdateShape();

        Vector3 pos = Depenetrate(transform.position);

        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 wish = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

        bool wasGrounded = grounded;
        ProbeGround(pos);

        if (grounded)
        {
            // Feet on walkable ground: the vector follows the slope under the feet, at full speed
            verticalSpeed = 0f;
            Vector3 along = wish.sqrMagnitude > 0f
                ? Vector3.ProjectOnPlane(wish, groundNormal).normalized * wish.magnitude
                : Vector3.zero;
            pos = CollideAndSlide(pos, along * dt, true, false);
        }
        else
        {
            // In the air (or on a slope too steep to stand on): walk and fall separately
            verticalSpeed -= gravity * dt;
            pos = CollideAndSlide(pos, wish * dt, false, false);

            float before = pos.y;
            pos = CollideAndSlide(pos, Vector3.up * verticalSpeed * dt, false, true);

            // Landed, hit the ceiling or slid on a steep slope: the vertical speed is what really happened
            float actual = (pos.y - before) / dt;
            if (verticalSpeed < 0f && actual > verticalSpeed)
                verticalSpeed = actual;
            else if (verticalSpeed > 0f && actual < verticalSpeed)
                verticalSpeed = actual;
        }

        // Stay on the ground going down slopes and stairs, instead of flying off them
        if ((wasGrounded || grounded) && verticalSpeed <= 0f)
            pos = SnapToGround(pos);

        transform.position = pos;
    }

    // Moves the capsule along delta, stopping at the colliders and sliding along them
    private Vector3 CollideAndSlide(Vector3 pos, Vector3 delta, bool onGround, bool vertical)
    {
        for (int i = 0; i < 4; i++)
        {
            float dist = delta.magnitude;
            if (dist < 1e-5f)
                break;

            Vector3 dir = delta / dist;
            if (!Sweep(pos, dir, dist + skinWidth, out RaycastHit hit))
            {
                pos += delta;
                break;
            }

            float travel = Mathf.Max(0f, hit.distance - skinWidth);
            pos += dir * travel;
            Vector3 rest = delta - dir * travel;

            Vector3 normal = hit.normal;
            bool walkable = IsWalkable(normal);

            // A seam between two faces of the ground (e.g. two triangles of a ramp) can give a rounded,
            // steep normal: if the contact is at the height of the feet and the face there is walkable,
            // it's still ground, not a wall
            if (onGround && !walkable)
            {
                Vector3 face = SurfaceNormal(hit);
                float height = Vector3.Dot(hit.point - groundPoint, groundNormal);
                if (IsWalkable(face) && height < skinWidth * 2f + 0.02f * Mathf.Abs(transform.lossyScale.y))
                {
                    normal = face;
                    walkable = true;
                }
            }

            // Falling onto walkable ground: stop there, don't slide sideways
            if (vertical && walkable)
                break;

            if (onGround && !walkable)
            {
                // A step: climb it and the movement of this frame is done
                if (TryStep(ref pos, rest))
                    break;

                // A wall or a steep slope: slide along it without climbing it
                normal = Vector3.ProjectOnPlane(normal, Vector3.up);
                if (normal.sqrMagnitude < 1e-6f)
                    break;
                normal.Normalize();
            }

            delta = Vector3.ProjectOnPlane(rest, normal);
        }

        return pos;
    }

    // Up, forward, down: if the player lands higher on walkable ground, it was a step
    private bool TryStep(ref Vector3 pos, Vector3 rest)
    {
        Vector3 flat = Vector3.ProjectOnPlane(rest, Vector3.up);
        float d = flat.magnitude;
        if (d < 1e-4f)
            return false;
        Vector3 forward = flat / d;

        float maxStep = stepHeight * Mathf.Abs(transform.lossyScale.y);

        // 1. up, unless something is above the head
        float up = maxStep;
        if (Sweep(pos, Vector3.up, maxStep + skinWidth, out RaycastHit above))
            up = Mathf.Max(0f, above.distance - skinWidth);
        if (up < skinWidth * 2f)
            return false;
        Vector3 p = pos + Vector3.up * up;

        // 2. forward, from up there
        if (Sweep(p, forward, d + skinWidth, out RaycastHit ahead))
        {
            float f = Mathf.Max(0f, ahead.distance - skinWidth);
            if (f < 1e-4f)
                return false;          // still blocked: it's a wall, not a step
            p += forward * f;
        }
        else
        {
            p += forward * d;
        }

        // 3. down onto the step
        if (!Sweep(p, Vector3.down, up + skinWidth * 2f, out RaycastHit below))
            return false;              // nothing to stand on
        if (!IsWalkable(SurfaceNormal(below)))
            return false;              // too steep to stand on

        pos = p + Vector3.down * Mathf.Max(0f, below.distance - skinWidth);
        return true;
    }

    // Looks under the feet: is there ground, how far, at which point and with which slope.
    // It casts the whole capsule straight down, starting a little higher: so on a slope it measures exactly
    // how far the capsule can go down, and it still finds the ground if the feet are slightly inside it.
    private void ProbeGround(Vector3 pos)
    {
        grounded = false;
        groundBelow = false;
        groundNormal = Vector3.up;

        float lift = radius * 0.5f;
        float distance = lift + skinWidth + groundSnap * Mathf.Abs(transform.lossyScale.y);

        if (!Sweep(pos + Vector3.up * lift, Vector3.down, distance, out RaycastHit hit))
            return;

        groundBelow = true;
        groundGap = hit.distance - lift;                // how far the capsule can go down (negative = a bit inside)
        groundPoint = hit.point;                        // contact point under the feet
        groundNormal = SurfaceNormal(hit);              // slope of the surface at that point

        grounded = IsWalkable(groundNormal) && groundGap <= skinWidth * 3f;
    }

    // Puts the player on walkable ground that is just under the feet (or lifts him out of it),
    // always leaving the skin gap
    private Vector3 SnapToGround(Vector3 pos)
    {
        ProbeGround(pos);

        if (!groundBelow || !IsWalkable(groundNormal))
            return pos;

        pos += Vector3.up * (skinWidth - groundGap);
        groundGap = skinWidth;
        grounded = true;
        return pos;
    }

    private bool IsWalkable(Vector3 normal)
    {
        return Vector3.Angle(normal, Vector3.up) <= maxSlope;
    }

    // The real slope at a contact: a capsule touching an edge or a seam gets a rounded normal,
    // so a short ray towards the contact point reads the face that is really there
    private Vector3 SurfaceNormal(RaycastHit hit)
    {
        Vector3 origin = hit.point + hit.normal * 0.05f;
        if (Physics.Raycast(origin, -hit.normal, out RaycastHit ray, 0.1f, collisionMask, QueryTriggerInteraction.Ignore)
            && ray.collider == hit.collider)
            return ray.normal;

        return hit.normal;
    }

    // Pushes the player out of any collider he is inside (e.g. he spawned a bit into the floor)
    private Vector3 Depenetrate(Vector3 pos)
    {
        GetPoints(pos, out Vector3 top, out Vector3 bottom);
        int n = Physics.OverlapCapsuleNonAlloc(top, bottom, radius, overlaps, collisionMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < n; i++)
        {
            Collider other = overlaps[i];
            if (IsMine(other))
                continue;

            if (Physics.ComputePenetration(capsule, pos, transform.rotation,
                                           other, other.transform.position, other.transform.rotation,
                                           out Vector3 direction, out float depth))
                pos += direction * (depth + 0.001f);
        }

        return pos;
    }

    // Capsule cast from pos: the nearest collider that isn't the player himself
    private bool Sweep(Vector3 pos, Vector3 dir, float dist, out RaycastHit hit)
    {
        GetPoints(pos, out Vector3 top, out Vector3 bottom);
        int n = Physics.CapsuleCastNonAlloc(top, bottom, radius, dir, hits, dist,
                                            collisionMask, QueryTriggerInteraction.Ignore);
        return Nearest(n, out hit);
    }

    private bool Nearest(int count, out RaycastHit nearest)
    {
        nearest = default(RaycastHit);
        float best = float.MaxValue;
        bool found = false;

        for (int i = 0; i < count; i++)
        {
            RaycastHit h = hits[i];

            // Distance 0 = already overlapping at the start: Depenetrate handles those
            if (h.distance <= 0f || IsMine(h.collider))
                continue;

            if (h.distance < best)
            {
                best = h.distance;
                nearest = h;
                found = true;
            }
        }

        return found;
    }

    private bool IsMine(Collider c)
    {
        return c.transform == transform || c.transform.IsChildOf(transform);
    }

    // Size of the capsule in the world (it follows the scale of the Character)
    private void UpdateShape()
    {
        Vector3 s = transform.lossyScale;
        radius = capsule.radius * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.z));
        float height = Mathf.Max(capsule.height * Mathf.Abs(s.y), radius * 2f);
        halfSegment = height * 0.5f - radius;
        centerOffset = transform.rotation * Vector3.Scale(capsule.center, s);
    }

    // Centers of the top and bottom spheres of the capsule, if the player were at pos
    private void GetPoints(Vector3 pos, out Vector3 top, out Vector3 bottom)
    {
        Vector3 center = pos + centerOffset;
        top = center + Vector3.up * halfSegment;
        bottom = center - Vector3.up * halfSegment;
    }

    // Scene view: contact point under the feet and slope of the ground (select the Character to see it)
    void OnDrawGizmosSelected()
    {
        if (!groundBelow)
            return;

        Gizmos.color = grounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundPoint, 0.05f);
        Gizmos.DrawLine(groundPoint, groundPoint + groundNormal * 0.5f);
    }
}
