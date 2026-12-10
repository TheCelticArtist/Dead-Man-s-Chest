using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// MainMenu and PauseMenu add this by themselves to every button, slider, toggle and dropdown.
// When the item is selected (keyboard, gamepad or mouse):
// - the background of the control changes color (button, slider handle, toggle box, dropdown, key button)
// - the texts inside the control get a dark color, so they stay readable on that background
//   (if the control has no visible background, like the ship buttons of the fog menu,
//   its texts take the highlight color instead)
// - the texts next to the control (Label, Value of the option rows) change color
// Moving the mouse over an item selects it, so mouse and keyboard always light up the same item.
public class MenuItem : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    private Color rowTextColor;
    private Color controlColor;
    private Color controlTextColor;
    private bool hasVisibleBackground;

    private TMP_Text[] texts;
    private Color[] normalColors;

    // Called by MainMenu / PauseMenu right after adding this component
    public void Setup(Color rowText, Color control, Color controlText)
    {
        rowTextColor = rowText;
        controlColor = control;
        controlTextColor = controlText;

        Selectable selectable = GetComponent<Selectable>();

        // A button whose Image is transparent has no visible background
        Graphic background = selectable.targetGraphic;
        hasVisibleBackground = background != null && background.enabled && background.color.a > 0.01f;

        // The background of the control takes the color when selected or under the mouse
        ColorBlock colors = selectable.colors;
        colors.selectedColor = controlColor;
        colors.highlightedColor = controlColor;
        selectable.colors = colors;
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetHighlighted(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetHighlighted(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Only a real mouse movement selects. When the list scrolls by itself under a still mouse
        // (e.g. while you use the arrows), the selection must not jump to the item under the cursor.
        if (Mouse.current == null || Mouse.current.delta.ReadValue() == Vector2.zero)
            return;

        Selectable selectable = GetComponent<Selectable>();

        if (selectable != null && selectable.IsInteractable() && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    private void SetHighlighted(bool highlighted)
    {
        if (texts == null)
            FindTexts();

        for (int i = 0; i < texts.Length; i++)
        {
            // Texts inside the control go dark (on its colored background), the others take the highlight color
            bool insideControl = texts[i].transform.IsChildOf(transform);
            Color selectedColor = insideControl && hasVisibleBackground ? controlTextColor : rowTextColor;

            texts[i].color = highlighted ? selectedColor : normalColors[i];
        }
    }

    // Done the first time the item is selected, when all its texts are visible
    private void FindTexts()
    {
        // In an option row (Label + control side by side) the whole row is used,
        // a normal button uses only its own text
        Transform item = transform.parent != null && transform.parent.GetComponent<HorizontalLayoutGroup>() != null
            ? transform.parent
            : transform;

        texts = item.GetComponentsInChildren<TMP_Text>();
        normalColors = new Color[texts.Length];

        for (int i = 0; i < texts.Length; i++)
            normalColors[i] = texts[i].color;
    }
}
