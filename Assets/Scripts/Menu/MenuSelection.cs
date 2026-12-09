using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Keyboard / gamepad selection, shared by MainMenu and PauseMenu
public static class MenuSelection
{
    // Prepares every item under root: highlight colors, mouse-over selection,
    // and lists that scroll by themselves to follow the selection
    public static void Setup(Transform root, Color rowTextColor, Color controlColor, Color controlTextColor)
    {
        foreach (Selectable selectable in root.GetComponentsInChildren<Selectable>(true))
        {
            // The items inside a dropdown list keep Unity's normal behaviour
            if (!(selectable is TMP_Dropdown) && selectable.GetComponentInParent<TMP_Dropdown>(true) != null)
                continue;

            // Scrollbars are used only with the mouse: the arrows skip them
            if (selectable is Scrollbar)
            {
                selectable.navigation = new Navigation { mode = Navigation.Mode.None };
                continue;
            }

            MenuItem item = selectable.gameObject.AddComponent<MenuItem>();
            item.Setup(rowTextColor, controlColor, controlTextColor);
        }

        foreach (ScrollRect scrollRect in root.GetComponentsInChildren<ScrollRect>(true))
            scrollRect.gameObject.AddComponent<ScrollToSelected>();
    }

    // Selects the first item (from the top) that can be used in the panel
    public static void SelectFirst(GameObject panel)
    {
        if (EventSystem.current == null || panel == null)
            return;

        foreach (Selectable selectable in panel.GetComponentsInChildren<Selectable>())
        {
            if (selectable.IsInteractable() && selectable.navigation.mode != Navigation.Mode.None)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(selectable.gameObject);
                return;
            }
        }
    }
}
