using UnityEngine;

[System.Serializable]
public class SmoothedAxis
{
    [Tooltip("Units/sec toward the target while input is held")]
    public float sensitivity = 3f;
    [Tooltip("Units/sec back to 0 when input is released")]
    public float gravity = 3f;
    [Tooltip("Jump to 0 when the input reverses direction")]
    public bool snap = true;
    public float deadZone = 0.001f;

    public float Value { get; private set; }

    public float Tick(float raw, float dt)
    {
        if (Mathf.Abs(raw) < deadZone) raw = 0f;

        // Snap: reversing direction resets to 0 instantly
        if (snap && raw != 0f && Value != 0f && Mathf.Sign(raw) != Mathf.Sign(Value))
            Value = 0f;

        float speed = (raw == 0f) ? gravity : sensitivity;
        Value = Mathf.MoveTowards(Value, raw, speed * dt);
        return Value;
    }

    public void Reset() => Value = 0f;
}