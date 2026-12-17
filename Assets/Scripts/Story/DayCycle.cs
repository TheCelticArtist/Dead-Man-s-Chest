using UnityEngine;
using UnityEngine.Rendering;

// The time of day, from dawn (5:00) to 4:00 at night.
// Each Task has an "Hour": when the task starts, the light moves smoothly to that hour.
// Put it on any GameObject of the game scene and drag in the Directional Light.
public class DayCycle : MonoBehaviour
{
    public const float FirstHour = 5f;   // dawn
    public const float LastHour = 28f;   // 4:00 of the next day (24 + 4)

    [Tooltip("The Directional Light: it's the sun during the day and the moon at night")]
    [SerializeField] private Light sun;
    [Tooltip("Y rotation of the light: turn it until the sun rises where you want")]
    [SerializeField] private float sunHeading = 270f;
    [Tooltip("Seconds to go from one task's hour to the next one")]
    [SerializeField] private float transitionTime = 8f;

    [Header("Through the day: left = 5:00 dawn, right = 4:00 night")]
    [SerializeField] private Gradient lightColor;
    [SerializeField] private AnimationCurve lightIntensity;
    [Tooltip("Light that comes from everywhere (the shadows are never darker than this)")]
    [SerializeField] private Gradient ambientColor;
    [Tooltip("Color of the fog (only if Fog is on in Window > Rendering > Lighting > Environment)")]
    [SerializeField] private Gradient fogColor;
    [Tooltip("Brightness of the skybox (only for skyboxes with an Exposure, like Skybox/Procedural)")]
    [SerializeField] private AnimationCurve skyExposure;

    [Header("Sea: blends a day material into a night material (same shader)")]
    [Tooltip("The Mesh Renderers of the sea (both Sea objects)")]
    [SerializeField] private Renderer[] seaRenderers;
    [Tooltip("How the sea looks during the day (e.g. a brighter copy of SeaNight)")]
    [SerializeField] private Material seaDay;
    [Tooltip("How the sea looks at night (e.g. SeaNight)")]
    [SerializeField] private Material seaNight;
    [Tooltip("0 = day material, 1 = night material (empty = default curve)")]
    [SerializeField] private AnimationCurve seaNightBlend;
    [Tooltip("Paint the horizon of the sea with the fog color, so sea and sky meet without a line")]
    [SerializeField] private bool seaHorizonFromFog = true;
    [Tooltip("Size, tiling, speed and direction of waves and foam are never blended: the shader multiplies them by the time, " +
             "so changing them makes the sea race for a few seconds. On: they come from the day material. Off: from the night material")]
    [SerializeField] private bool seaPatternFromDay = true;
    [Tooltip("The properties of the sea shader that are not blended (see above)")]
    [SerializeField] private string[] seaPatternProperties =
    {
        "_WaveLength", "_WaveTileSize", "_WaveSpeed", "_WaveDirections", "_WaveRiverLength", "_WaveRiverWidth",
        "_NormalScale", "_NormalSpeed",
        "_SurfaceFoamTiling", "_SurfaceFoamSpeed", "_SurfaceFoamDirection", "_FoamUVsOffset",
        "_IntersectionFoamTiling", "_IntersectionFoamSpeed", "_IntersectionFoamDirection",
        "_RefractionScale", "_RefractionSpeed", "_GradientRefractionScale",
        "_CaveScale", "_CaveOffset"
    };

    private static DayCycle instance;

    // Current hour and the hour we're moving to (5..28)
    private float hour = FirstHour;
    private float targetHour = FirstHour;
    private float hoursPerSecond;

    private Material sky;
    private Material sea;

    // Default colors, set when the component is added (or with Reset in its ⋮ menu).
    // On the curves and gradients: 0 = 5:00 dawn, 0.087 = 7:00, 0.217 = 10:00, 0.478 = 16:00,
    // 0.565 = 18:00, 0.609 = 19:00, 0.652 = 20:00, 1 = 4:00 at night.
    void Reset()
    {
        lightColor = MakeGradient(
            new float[] { 0f, 0.087f, 0.217f, 0.478f, 0.565f, 0.609f, 0.652f, 1f },
            new Color[] {
                new Color(1f, 0.5f, 0.3f),      // 5:00 dawn
                new Color(1f, 0.8f, 0.6f),      // 7:00
                new Color(1f, 0.96f, 0.88f),    // 10:00
                new Color(1f, 0.9f, 0.75f),     // 16:00
                new Color(1f, 0.55f, 0.3f),     // 18:00 sunset
                new Color(0.8f, 0.25f, 0.2f),   // 19:00
                new Color(0.55f, 0.65f, 0.95f), // 20:00 moon
                new Color(0.45f, 0.5f, 0.8f) }); // 4:00

        lightIntensity = new AnimationCurve(
            new Keyframe(0f, 0.5f), new Keyframe(0.087f, 1.1f), new Keyframe(0.217f, 1.6f), new Keyframe(0.478f, 1.5f),
            new Keyframe(0.565f, 0.9f), new Keyframe(0.609f, 0.05f), new Keyframe(0.652f, 0.35f), new Keyframe(1f, 0.2f));

        ambientColor = MakeGradient(
            new float[] { 0f, 0.217f, 0.565f, 0.652f, 1f },
            new Color[] {
                new Color(0.35f, 0.3f, 0.35f),
                new Color(0.55f, 0.55f, 0.6f),
                new Color(0.5f, 0.4f, 0.4f),
                new Color(0.12f, 0.13f, 0.2f),
                new Color(0.06f, 0.06f, 0.1f) });

        fogColor = MakeGradient(
            new float[] { 0f, 0.217f, 0.565f, 0.652f, 1f },
            new Color[] {
                new Color(0.75f, 0.6f, 0.55f),
                new Color(0.7f, 0.78f, 0.85f),
                new Color(0.85f, 0.55f, 0.4f),
                new Color(0.1f, 0.12f, 0.18f),
                new Color(0.03f, 0.04f, 0.07f) });

        seaNightBlend = DefaultSeaBlend();

        skyExposure = new AnimationCurve(
            new Keyframe(0f, 0.6f), new Keyframe(0.217f, 1.3f), new Keyframe(0.565f, 0.9f), new Keyframe(0.652f, 0.15f), new Keyframe(1f, 0.05f));
    }

    void Awake()
    {
        instance = this;

        // The ambient light is a single color, changed by this script
        RenderSettings.ambientMode = AmbientMode.Flat;

        // Work on a copy of the skybox, so the changes don't modify the material in the project
        if (RenderSettings.skybox != null)
        {
            sky = new Material(RenderSettings.skybox);
            RenderSettings.skybox = sky;
        }

        // The sea gets its own material, blended at runtime: the two materials in the project stay as they are
        if (seaDay != null && seaNight != null && seaRenderers != null && seaRenderers.Length > 0)
        {
            sea = new Material(seaNight);
            foreach (Renderer seaRenderer in seaRenderers)
                seaRenderer.sharedMaterial = sea;

            if (seaNightBlend == null || seaNightBlend.length == 0)
                seaNightBlend = DefaultSeaBlend();
        }

        Apply();
    }

    // Moves smoothly to an hour (0-24 clock: 14.5 = 14:30, 1 = 1:00 at night). Negative = no change.
    public static void GoTo(float clockHour)
    {
        if (instance == null || clockHour < 0f)
            return;

        instance.targetHour = ToDayHour(clockHour);
        instance.hoursPerSecond = Mathf.Abs(instance.targetHour - instance.hour) / Mathf.Max(instance.transitionTime, 0.01f);
    }

    // Jumps to an hour at once (used when a save is loaded)
    public static void Set(float clockHour)
    {
        if (instance == null || clockHour < 0f)
            return;

        instance.hour = ToDayHour(clockHour);
        instance.targetHour = instance.hour;
        instance.Apply();
    }

    // 1:00 at night becomes 25, so the day goes from 5 to 28 without jumping back
    private static float ToDayHour(float clockHour)
    {
        if (clockHour < FirstHour)
            clockHour += 24f;

        return Mathf.Clamp(clockHour, FirstHour, LastHour);
    }

    void Update()
    {
        if (hour == targetHour)
            return;

        hour = Mathf.MoveTowards(hour, targetHour, hoursPerSecond * Time.deltaTime);
        Apply();
    }

    private void Apply()
    {
        // 0 at dawn, 1 at 4:00
        float t = (hour - FirstHour) / (LastHour - FirstHour);

        sun.color = lightColor.Evaluate(t);
        sun.intensity = lightIntensity.Evaluate(t);
        sun.transform.rotation = Quaternion.Euler(LightHeight(hour), sunHeading, 0f);

        RenderSettings.ambientLight = ambientColor.Evaluate(t);
        RenderSettings.fogColor = fogColor.Evaluate(t);

        if (sky != null && sky.HasProperty("_Exposure"))
            sky.SetFloat("_Exposure", skyExposure.Evaluate(t));

        if (sea != null)
        {
            sea.Lerp(seaDay, seaNight, Mathf.Clamp01(seaNightBlend.Evaluate(t)));
            KeepSeaPattern();

            if (seaHorizonFromFog && sea.HasProperty("_HorizonColor"))
                sea.SetColor("_HorizonColor", RenderSettings.fogColor);
        }
    }

    // Puts back the wave and foam pattern after the blend: colors and brightness change with the hour,
    // the movement of the sea never does
    private void KeepSeaPattern()
    {
        Material source = seaPatternFromDay ? seaDay : seaNight;

        foreach (string property in seaPatternProperties)
        {
            if (string.IsNullOrEmpty(property) || !source.HasProperty(property))
                continue;

            if (source.HasFloat(property))
                sea.SetFloat(property, source.GetFloat(property));
            else if (source.HasVector(property))
                sea.SetVector(property, source.GetVector(property));
        }
    }

    // Height of the light in the sky, in degrees: the sun until 19:00, then the moon.
    // At 19:00 the light is almost off, so the jump from sun to moon isn't visible.
    private static float LightHeight(float h)
    {
        if (h < 19f)
            return Mathf.Clamp((h - 6f) * 15f, 2f, 178f);

        return 15f + (h - 19f) * 12f;
    }

    // Day sea until late afternoon, night sea from 20:00; at dawn it's still a bit dark
    private static AnimationCurve DefaultSeaBlend()
    {
        return new AnimationCurve(
            new Keyframe(0f, 0.6f),      // 5:00
            new Keyframe(0.087f, 0.15f), // 7:00
            new Keyframe(0.13f, 0f),     // 8:00
            new Keyframe(0.522f, 0f),    // 17:00
            new Keyframe(0.587f, 0.5f),  // 18:30
            new Keyframe(0.652f, 1f),    // 20:00
            new Keyframe(1f, 1f));       // 4:00
    }

    // Builds a gradient from a list of times (0..1) and colors
    private static Gradient MakeGradient(float[] times, Color[] colors)
    {
        GradientColorKey[] colorKeys = new GradientColorKey[times.Length];
        for (int i = 0; i < times.Length; i++)
            colorKeys[i] = new GradientColorKey(colors[i], times[i]);

        Gradient gradient = new Gradient();
        gradient.SetKeys(colorKeys, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return gradient;
    }
}
