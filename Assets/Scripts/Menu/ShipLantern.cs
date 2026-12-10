using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on a button of the main menu. The button is linked to a ship in the fog:
// - its text floats on screen just under the ship's lantern
// - the lantern lights up while the button is selected, and goes dim when it isn't
// - FogMenu decides the lantern color and whether the ship is still whole or a wreck
[RequireComponent(typeof(Button))]
public class ShipLantern : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [Header("Ship")]
    [Tooltip("The lantern of the ship: the text follows it")]
    [SerializeField] private Transform lantern;
    [SerializeField] private Light lanternLight;
    [Tooltip("The glowing sphere of the lantern (optional)")]
    [SerializeField] private Renderer lanternGlow;
    [SerializeField] private GameObject intactShip;
    [SerializeField] private GameObject wreckShip;
    [Tooltip("Progress of the game (0 = start, 1 = end) from which this ship is a wreck")]
    [SerializeField, Range(0f, 1f)] private float wreckAt = 1f;

    [Header("Light")]
    [SerializeField] private float dimIntensity = 0.3f;
    [SerializeField] private float litIntensity = 4f;
    [Tooltip("How fast the lantern turns on and off")]
    [SerializeField] private float fadeSpeed = 4f;

    [Header("Text")]
    [Tooltip("Where the text goes, compared to the lantern (in canvas pixels)")]
    [SerializeField] private Vector2 labelOffset = new Vector2(0f, -50f);
    [Tooltip("Transparency of the text when the button can't be used (e.g. Continue with no save)")]
    [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.3f;

    private bool selected;
    private float brightness;   // 0 = dim, 1 = lit
    private Color color = new Color(1f, 0.75f, 0.4f);
    private MaterialPropertyBlock block;

    private Camera cam;
    private Canvas canvas;
    private Button button;
    private TMP_Text label;

    void Awake()
    {
        cam = Camera.main;
        canvas = GetComponentInParent<Canvas>().rootCanvas;
        button = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>();
    }

    public void OnSelect(BaseEventData eventData)
    {
        selected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
    }

    // The text follows the lantern on screen
    void LateUpdate()
    {
        if (lantern != null && cam != null)
        {
            Vector3 screenPoint = cam.WorldToScreenPoint(lantern.position);
            RectTransform parent = (RectTransform)transform.parent;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, uiCamera, out Vector2 localPoint))
                transform.localPosition = localPoint + labelOffset;
        }

        // A button that can't be used is almost transparent
        if (label != null)
            label.alpha = button.IsInteractable() ? 1f : disabledAlpha;
    }

    // Called by FogMenu every frame, also while the main panel is hidden (so the lantern goes dim)
    public void Tick()
    {
        float target = selected && gameObject.activeInHierarchy ? 1f : 0f;
        brightness = Mathf.MoveTowards(brightness, target, fadeSpeed * Time.unscaledDeltaTime);

        // A lantern in the wind: the light trembles a little
        // (each button has a different position in the list, so each lantern trembles differently)
        float flicker = 0.85f + 0.3f * Mathf.PerlinNoise(Time.unscaledTime * 3f, transform.GetSiblingIndex() * 10f);
        float intensity = Mathf.Lerp(dimIntensity, litIntensity, brightness) * flicker;

        if (lanternLight != null)
        {
            lanternLight.color = color;
            lanternLight.intensity = intensity;
        }

        if (lanternGlow != null)
        {
            if (block == null)
                block = new MaterialPropertyBlock();

            // Changes only this sphere, not the material asset
            lanternGlow.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color * Mathf.Lerp(0.25f, 1f, brightness) * flicker);
            lanternGlow.SetPropertyBlock(block);
        }
    }

    // Called by FogMenu: color of the lantern and whole ship / wreck, from the game progress
    public void SetProgress(float progress, Color lanternColor)
    {
        color = lanternColor;

        bool wreck = progress >= wreckAt;

        if (intactShip != null)
            intactShip.SetActive(!wreck);

        if (wreckShip != null)
            wreckShip.SetActive(wreck);
    }
}