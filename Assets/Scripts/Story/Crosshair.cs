using UnityEngine;
using UnityEngine.UI;

// The dot in the middle of the screen. It gets bigger and changes color
// when the player is looking at something he can use, within reach.
// Put it on a small Image at the center of the game Canvas.
[RequireComponent(typeof(Image))]
public class Crosshair : MonoBehaviour
{
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.4f, 1f);
    [Tooltip("How much bigger the dot gets when the player looks at something usable")]
    [SerializeField] private float activeScale = 1.6f;

    private Image image;

    void Awake()
    {
        image = GetComponent<Image>();

        // The dot must never block the mouse
        image.raycastTarget = false;
    }

    void Update()
    {
        // Hidden during pause, cutscenes, pages and while zooming (spyglass)
        image.enabled = !PauseMenu.IsPaused && !FirstPersonController.Locked && !LetterPage.IsOpen
                        && FirstPersonController.ZoomFactor >= 1f;

        bool canUse = PlayerInteractor.Target != null;
        image.color = canUse ? activeColor : normalColor;
        transform.localScale = Vector3.one * (canUse ? activeScale : 1f);
    }
}
